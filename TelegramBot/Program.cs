using Telegram.Bot;
using Telegram.Bot.Polling;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.ReplyMarkups;
using static System.Runtime.InteropServices.JavaScript.JSType;

using var cts = new CancellationTokenSource();
var bot = new TelegramBotClient("8431346842:AAGx4Y6BeNThOCPmSr4rI_hxQo2YRkuAp6A", cancellationToken: cts.Token);
var me = await bot.GetMe();
bot.OnError += OnError;
bot.OnMessage += OnMessage;
bot.OnUpdate += OnUpdate;

Console.WriteLine($"@{me.Username} is running... Press Enter to terminate");
Console.ReadLine();
cts.Cancel();

async Task OnMessage(Message msg, UpdateType type)
{
    

    if (msg.Text == "/start")
    {
        await bot.SendMessage(msg.Chat, "Welcome! Pick one direction",
            replyMarkup: new InlineKeyboardMarkup().AddButtons("Left", "Right"));
    }

    if (msg.Text == "Проверка" | msg.Text == "проверка")
    {
        await bot.SendMessage(msg.Chat, "Проверка бота: работа корректна");
    }

    if (msg.Text == "Привет" | msg.Text == "привет")
    {
        await bot.SendMessage(msg.Chat, "Привет, Габриель!");
    }

    if (msg.Text == "Картинка" | msg.Text == "картинка")
    {
        await bot.SendPhoto(msg.Chat, "https://i.pinimg.com/736x/e8/1e/72/e81e72f016d7fbc0d994cfcadb702cfd.jpg");
    }

    if (msg.Text == "Видео" | msg.Text == "видео")
    {
        await bot.SendVideo(
            chatId: msg.Chat.Id,
            video: InputFile.FromUri("https://video-preview.s3.yandex.net/IEg1NQIAAAA.mp4"),
            caption: "Как наладить отношения с тёщей");
    }

    if (msg.Text == "Стикер" | msg.Text == "стикер")
    {
        await bot.SendSticker(msg.Chat, "CAACAgIAAxkBAAIDwGjVjDxkLTjQl5gxnDVpK46xqsitAAJ-GQACHiDBS43V6msCr8MXNgQ");
    }

    if (msg.Text == "Кнопки" | msg.Text == "кнопки")
    {
        await bot.SendMessage(msg.Chat, "Оцените работу", replyMarkup: new InlineKeyboardMarkup().AddButtons("Поставить 5", "Поставить 5+"));
    }

    if (msg.Text == "Совет от разработчика" | msg.Text == "совет от разработчика")
    {
        await bot.SendMessage(msg.Chat, "Совет -- Никогда не делайте телеграмм ботов, просто заплатите чтобы вам их кто-то сделал 🥲");
        await bot.SendSticker(msg.Chat, "CAACAgIAAxkBAAID7mjaH11h26hTdO2WVzTWxprN8kDXAALqQAADbtFJU3JXhbVt1k02BA");
    }

    if (msg.Text == "Пасхалка" | msg.Text == "пасхалка")
    {
        await bot.SendMessage(msg.Chat,
            "Если ж тёща вам не рада,\r\nБьёт в упор словесным градом,\r\nНос пытается совать\r\nВ кошелёк, в карман, в кровать,-\r\nВам с ней ссориться не надо:\r\nПусть жена даст маме знать,\r\nЧто командовать парадом\r\nВсё равно здесь будет зять...");
        await bot.SendMessage(msg.Chat, "Вот и всё! Запомни, кто бы что не говорил, заправлять всем будешь ты!!");
    }

    if (msg.Text == "Совет от тёщи" | msg.Text == "совет от тёщи")
    {
        await bot.SendMessage(msg.Chat, "Хочешь совет от тёщи?", replyMarkup: new InlineKeyboardMarkup().AddButton("Получить совет от тёщи"));
    }

    else if (msg.Text != "/start" && msg.Text != "Проверка" && msg.Text != "проверка" &&
             msg.Text != "Привет" && msg.Text != "привет" && msg.Text != "Картинка" &&
             msg.Text != "картинка" && msg.Text != "Видео" && msg.Text != "видео" &&
             msg.Text != "Стикер" && msg.Text != "стикер" && msg.Text != "Кнопки" &&
             msg.Text != "кнопки" && msg.Text != "Совет от разработчика" && msg.Text != "cовет от разработчика" &&
             msg.Text != "Совет от тёщи" && msg.Text != "совет от тёщи" && msg.Text != "Пасхалка" && msg.Text != "пасхалка")
    {
        await bot.SendMessage(
            chatId: msg.Chat.Id,
            text: "Я понимаю только: Проверка, Привет, Картинка, Видео, Стикер, Кнопки, Совет от разработчика, Совет от тёщи");
    }
}

async Task OnError(Exception exception, HandleErrorSource source)
{
    Console.WriteLine(exception); // just dump the exception to the console
}

async Task OnUpdate(Update update)
{
    string[] answers =
    {
    "Помогай ей по дому, это не только её обязанность",
    "Будь внимательным к её настроению и здоровью",
    "Не забывай про романтику и маленькие сюрпризы",
    "Умей слушать, а не просто ждать своей очереди говорить",
    "Береги её, будь надёжной опорой",
    "Не сиди весь вечер в телефоне/за играми",
    "Учись делать что-то по дому сам: пожарить яичницу, починить полку",
    "Находи время для отдыха вдвоём, без друзей и родственников",
    "Хвали её cooking, даже если что-то пошло не так",
    "Уступай в мелочах, сохраняй мир в семье"
    };

    int[] check = { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };
    Random rnd = new Random();

    if (update is { CallbackQuery: { } query }) // non-null CallbackQuery
    {
        if (query.Data == "Поставить 5") 
        {
            await bot.SendMessage(query.Message!.Chat, "Вот-вот! Справедливая оценка!");
        }

        if (query.Data == "Поставить 5+")
        {
            await bot.SendMessage(query.Message!.Chat, "Ну ладно вам 😁 \nИ просто 5 будет достаточно 😉");
        }

        if (query.Data == "Получить совет от тёщи")
        {
            while (true)
            {
                int choise = rnd.Next(answers.Length);

                if (check[choise] == 0)
                {
                    string random_answer = answers[choise];
                    await bot.SendMessage(query.Message!.Chat, random_answer);
                    check[choise] = 1;
                    break;
                }

                if ((check.Count(x => x == 0)) == 0) 
                {
                    Array.Fill(check, 0);
                }
            }

        }
    }
}