# HTTPTasks

## Завдання 1: Дослідження HTTP «вручну» через telnet/curl

**Яку версію HTTP повернув сервер у відповіді?**

httpbin.org/get та example.com оба повернули мені версію HTTP/1.1

**Які заголовки є в кожній відповіді? Що означають Content-Type, Content-Length, Server?**

Заголовки по типу версії, дати створення відповіді, вид та довжина контенту, і т.д

Content-Type - означає тип передаваємого контенту, наприклад application/json, text/html

Content-Length - довжина цього контенту

Server - Веб-сервер та його версія, на який ми відправили пакет

**Що таке Keep-Alive? Навіщо він потрібен порівняно з HTTP/1.0?**

Коли ми передаємо, або отримуємо інформацію з сервера, створюється провод TCP, А Keep-Alive в свою чергу робить можливість видаляти провод після деякого часу, та максимальне число пакетів яке можна передати через провод.

## Завдання 2: HTTP методи та коди відповідей

**Доповніть таблицю HTTP методів:**

| Метод   | Призначення                      | Ідемпотентний? |
| ------- | -------------------------------- | -------------- |
| GET     | Отримати ресурс                  | Так            |
| POST    | Створити ресурс / надіслати дані | Ні             |
| PUT     | Замінити ресурс повністю         | Так            |
| PATCH   | Частково оновити ресурс          | Ні             |
| DELETE  | Видалити ресурс                  | Так            |
| HEAD    | GET без тіла відповіді           | Так            |
| OPTIONS | Визначити можливість сервера     | Ні             |

**Доповніть таблицю кодів відповіді:**

| Код | Назва                 | Коли використовується      |
| --- | --------------------- | -------------------------- |
| 200 | OK                    | Успішний запит             |
| 201 | Created               | Ресурс створено (POST/PUT) |
| 301 | Moved Permanently     | Постійне перенаправлення   |
| 302 | Found                 | Тимчасове перенаправлення  |
| 304 | Not Modified          | Сторінка не буле змінена   |
| 307 | Temporary Redirect    | Адрес сторінки перенаправлений не назавжди |
| 308 | Permanent Redirect    | Адрес сторінки перенаправлений назавжди |
| 400 | Bad Request           | Невірний запит від клієнта |
| 401 | Unauthorized          | Потрібна автентифікація    |
| 403 | Forbidden             | Доступ до сторінки заборонений |
| 404 | Not Found             | Користувач перейшов не на сторінку якої нема |
| 500 | Internal Server Error | Сталась проблема з сервером |

**Чим відрізняється 301 від 302?**

301 - Ресурс переміщено назавжди. Всі наступні запити повинні бути спрямовані по вказаному новому URI

302 - Ресурс тимчасово переміщено. Використовується для перенаправлення на іншу сторінку і додатково містить в собі url-посилання на http локацію

**Навіщо браузер кешує 301, але не кешує 302?**

Тому що 301 - це вже затверджено що ресурс знаходиться саме на тій позиції, а кешування 302 суперечить його призначенню: якщо сервер вирішить повернути користувача на оригінальну адресу, браузер цього ніколи не дізнається.

**Чим відрізняється 401 від 403?**

401 - Щоб потрапити на сторінку, треба автентифікація

403 - Щоб потрапити на сторінку, треба мати доступ

## Завдання 3: Структура HTTP запиту та відповіді

**Намалюйте або опишіть структуру HTTP запиту та відповіді:**

**HTTP Запит:**

Рядок запиту: GET example.com HTTPS

Заголовки: Age: 8118. Allow: GET, HEAD. Content-Type: text/html. Server: cloudfare

**HTTP Відповідь:**

Рядок статуту: HTTPS 200

Заголовки: Age: 8118. Allow: GET, HEAD. Content-Type: text/html. Server: cloudfare

Тіло:


    <html lang="en">
    <head>
        <title>Example Domain</title>
        <meta name="viewport" content="width=device-width, initial-scale=1">
        <style>
            body {
                background: #eee;
                width: 60vw;
                margin: 15vh auto;
                font-family: system-ui,sans-serif
            }

            h1 {
                font-size: 1.5em
            }

            div {
                opacity: 0.8
            }

            a:link,a:visited {
                color: #348
            }
        </style>
    </head>
    <body>
        <div>
            <h1>Example Domain</h1>
            <p>This domain is for use in documentation examples without needing permission. Avoid use in operations.</p>
            <p>
                <a href="https://iana.org/domains/example">Learn more</a>
            </p>
        </div>
    </body>
</html>

**Яким роздільником розділяються заголовки від тіла запиту/відповіді?**

Заголовки від тіла запиту/відповіді розділяються порожнім рядком АБО CR LF CR LF

**Що буде, якщо Content-Type не збігається з реальним вмістом тіла?**

Зловмисник може завантажити файл з нешкідливим Content-Type, але браузер виконає його як скрипт.

## Завдання 4 і 5 є в папці MainProgram

## Завдання 4

**Спробуйте зробити запит до неіснуючого URL — що повертає StatusCode?**

Status: 404 NotFound

Date: Wed, 20 May 2026 16:56:24 GMT

Connection: keep-alive

Server: gunicorn/19.9.0

Access-Control-Allow-Origin: *

Access-Control-Allow-Credentials: true


    <!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 3.2 Final//EN">
    <title>404 Not Found</title>
    <h1>Not Found</h1>
    <p>The requested URL was not found on the server.  If you entered the URL manually please check your spelling and try again.</p>

**Порівняйте вивід з результатом curl -v з Завдання 1.**

curl -v показує те саме, але більш детально

## Завдання 5

**Що сервер httpbin.org повернув у полі json відповіді? Чи збіглося з тим, що ви надіслали?**

    {
        "args": {},
        "data": "{\"name\":\"Student\",\"course\":\"Networking\"}",
        "files": {},
        "form": {},
        "headers": {
            "Content-Length": "40",
            "Content-Type": "application/json; charset=utf-8",
            "Host": "httpbin.org",
            "X-Amzn-Trace-Id": "Root=1-6a0de831-772c8ce96e8a441073a957fc"
        },
        "json": {
            "course": "Networking",
            "name": "Student"
        },
        "origin": "213.109.148.143",
        "url": "https://httpbin.org/post"
    }

Збіглося, тому що ми передали наше ім'я, курс, та тип контенту

**Навіщо потрібен заголовок Content-Type? Що буде без нього?**

Без Content-Type отримувач не знає - це JSON, HTML, чи бінарний файл.

Що буде без нього: Браузер увімкне MIME sniffing, спробує сам вгадати тип по вмісту.