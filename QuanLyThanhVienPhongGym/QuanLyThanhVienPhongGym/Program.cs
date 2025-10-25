

using System;
using System.IO;
using System.Collections.Generic;

class ThanhVien
{
    public string Id { get; set; }
    public string Gender { get; set; }
    public string Birthday { get; set; }
    public string Age { get; set; }
    public string AbonomentType { get; set; }
    public string VisitPerWeek { get; set; }
    public string DaysPerWeek { get; set; }
    public string AttendGroupLesson { get; set; }
    public string FavGroupLesson { get; set; }
    public string AvgTimeCheckIn { get; set; }
    public string AvgTimeCheckOut { get; set; }
    public string AvgTimeInGym { get; set; }
    public string DrinkAbo { get; set; }
    public string FavDrink { get; set; }
    public string PersonalTraining { get; set; }
    public string NamePersonalTrainer { get; set; }
    public string UsesSauna { get; set; }

    public override string ToString()
    {
        return $"{Id}, {Gender}, {Birthday}, {Age}, {AbonomentType}, {VisitPerWeek}, {DaysPerWeek}, {AttendGroupLesson}, {FavGroupLesson}, {AvgTimeCheckIn}, {AvgTimeCheckOut}, {AvgTimeInGym}, {DrinkAbo}, {FavDrink}, {PersonalTraining}, {NamePersonalTrainer}, {UsesSauna}";
    }
}

class ReadCsv
{
    static List<ThanhVien> ReadCsvFile(string filePath)
    {
        List<ThanhVien> danhSach = new List<ThanhVien>();

        try
        {
            string[] lines = File.ReadAllLines(filePath);

            // Bỏ dòng đầu tiên (header)
            for (int i = 1; i < lines.Length; i++)
            {
                string[] values = lines[i].Split(',');

                if (values.Length == 17)
                {
                    ThanhVien tv = new ThanhVien
                    {
                        Id = values[0],
                        Gender = values[1],
                        Birthday = values[2],
                        Age = values[3],
                        AbonomentType = values[4],
                        VisitPerWeek = values[5],
                        DaysPerWeek = values[6],
                        AttendGroupLesson = values[7],
                        FavGroupLesson = values[8],
                        AvgTimeCheckIn = values[9],
                        AvgTimeCheckOut = values[10],
                        AvgTimeInGym = values[11],
                        DrinkAbo = values[12],
                        FavDrink = values[13],
                        PersonalTraining = values[14],
                        NamePersonalTrainer = values[15],
                        UsesSauna = values[16]
                    };
                    danhSach.Add(tv);
                }
            }

            Console.WriteLine("Đọc file CSV thành công!\n");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Lỗi khi đọc file: {ex.Message}");
        }

        return danhSach;
    }

    static void Main()
    {
        string csvFilePath = "gym_members.csv"; // Đặt tên giống file bạn muốn đọc
        List<ThanhVien> danhSachThanhVien = ReadCsvFile(csvFilePath);

        Console.WriteLine("===== DANH SÁCH THÀNH VIÊN PHÒNG GYM =====\n")
        foreach (var tv in danhSachThanhVien)
        {
            Console.WriteLine(tv);
        }

        Console.WriteLine("\nTổng số thành viên: " + danhSachThanhVien.Count);
        Console.ReadLine();
    }
}