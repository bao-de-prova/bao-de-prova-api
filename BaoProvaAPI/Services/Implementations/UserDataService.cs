using BaoProvaAPI.Models;
using BaoProvaAPI.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BaoProvaAPI.Services.Implementations
{
    public class UserDataService : IUserDataService
    {
        private readonly AppDbContext _db;
        private readonly IUserService _userService;

        public UserDataService(AppDbContext db, IUserService userService)
        {
            _db = db;
            _userService = userService;
        }

        public void SaveUserAnswer(UserData userData)
        {
            var user = _userService.GetUserById(userData.UserId);

            if (user == null)
                throw new Exception($"Usuário {userData.UserId} não existe.");
            if (userData.Timestamp == default)
                userData.Timestamp = DateTime.Now;

            _db.UserDataRecords.Add(userData);
            _db.SaveChanges();
        }

        public List<UserData> GetUserHistory(int userId)
        {
            return _db.UserDataRecords.Where(ud => ud.UserId == userId).OrderByDescending(ud => ud.Timestamp).ToList();

        }

        public UserStats GetUserStats(int userId)
        {
            var data = _db.UserDataRecords.Where(ud => ud.UserId == userId).ToList();

            int total = data.Count;
            int correct = data.Count(ud => ud.IsCorrect);

            return new UserStats
            {
                UserId = userId,
                TotalQuestions = total,
                CorrectAnswers = correct,
                WrongAnswers = total - correct,
                Score = CalculateScore(data),
                Accuracy = total > 0 ? correct * 100.0 / total : 0
            };
        }

        public List<RankingEntry> GetRanking()
        {
            return _db.UserDataRecords
                .GroupBy(ud => ud.UserId)
                .Select(g => new {
                    UserId = g.Key,
                    Records = g.ToList()
                })
                .ToList()
                .Select(g =>
                {
                    var user = _userService.GetUserById(g.UserId);

                    return new RankingEntry
                    {
                        UserId = g.UserId,
                        UserName = user?.Name ?? "Desconhecido",
                        Score = CalculateScore(g.Records),
                        TotalQuestions = g.Records.Count,
                        CorrectAnswers = g.Records.Count(r => r.IsCorrect)
                    };
                })
                .OrderByDescending(r => r.Score)
                .ToList();
        }

        private static int CalculateScore(List<UserData> userData)
        {
            return userData.Sum(ud => ud.IsCorrect ? 10 : -2);
        }
    }
}
