using System;

namespace Taller01
{
    public class Time
    {
        // --- Fields (campos privados)
        private int _hour;
        private int _minute;
        private int _second;
        private int _millisecond;

        // --- Properties (con validación)
        public int Hour
        {
            get => _hour;
            set
            {
                if (!ValidHour(value))
                    throw new ArgumentException($"The hour: {value}, is not valid.");
                _hour = value;
            }
        }

        public int Minute
        {
            get => _minute;
            set
            {
                if (!ValidMinute(value))
                    throw new ArgumentException($"The minute: {value}, is not valid.");
                _minute = value;
            }
        }

        public int Second
        {
            get => _second;
            set
            {
                if (!ValidSecond(value))
                    throw new ArgumentException($"The second: {value}, is not valid.");
                _second = value;
            }
        }

        public int Millisecond
        {
            get => _millisecond;
            set
            {
                if (!ValidMillisecond(value))
                    throw new ArgumentException($"The millisecond: {value}, is not valid.");
                _millisecond = value;
            }
        }

        // --- Constructors (5 sobrecargas)
        public Time() : this(0, 0, 0, 0) { }

        public Time(int hour) : this(hour, 0, 0, 0) { }

        public Time(int hour, int minute) : this(hour, minute, 0, 0) { }

        public Time(int hour, int minute, int second) : this(hour, minute, second, 0) { }

        public Time(int hour, int minute, int second, int millisecond)
        {
            Hour = hour;               // -> valida y asigna
            Minute = minute;
            Second = second;
            Millisecond = millisecond;
        }

        // --- Conversión a unidades
        public long ToMilliseconds()
        {
            // ((h * 60 + m) * 60 + s) * 1000 + ms
            return (((_hour * 60L + _minute) * 60L + _second) * 1000L + _millisecond);
        }

        public long ToSeconds()
        {
            // (h * 60 + m) * 60 + s
            return ((_hour * 60L + _minute) * 60L + _second);
        }

        public long ToMinutes()
        {
            // h * 60 + m
            return (_hour * 60L + _minute);
        }

        // --- Formato de salida
        public override string ToString()
        {
            // Importante: "hh" = 12 horas, "tt" = AM/PM, "fff" = milisegundos
            var dt = new DateTime(1, 1, 1, _hour, _minute, _second, _millisecond);
            return dt.ToString("hh:mm:ss.fff tt");
        }

        // --- ¿Pasa al otro día al sumar con 'other'?
        public bool IsOtherDay(Time other)
        {
            long totalMs = this.ToMilliseconds() + other.ToMilliseconds();
            long dayMs = 24L * 60 * 60 * 1000;
            return totalMs >= dayMs;
        }

        // --- Suma de tiempos (con acarreos)
        public Time Add(Time other)
        {
            int ms = this._millisecond + other._millisecond;
            int sec = this._second + other._second;
            int min = this._minute + other._minute;
            int hr = this._hour + other._hour;

            // 1) milisegundos -> segundos
            if (ms > 999)
            {
                sec += ms / 1000;
                ms %= 1000;
            }

            // 2) segundos -> minutos
            if (sec > 59)
            {
                min += sec / 60;
                sec %= 60;
            }

            // 3) minutos -> horas
            if (min > 59)
            {
                hr += min / 60;
                min %= 60;
            }

            // 4) horas -> día siguiente (mantener 0..23)
            if (hr > 23)
            {
                hr %= 24;
            }

            return new Time(hr, min, sec, ms);
        }

        // --- Métodos de validación (como en el diagrama)
        private static bool ValidHour(int h) => h >= 0 && h <= 23;
        private static bool ValidMinute(int m) => m >= 0 && m <= 59;
        private static bool ValidSecond(int s) => s >= 0 && s <= 59;
        private static bool ValidMillisecond(int ms) => ms >= 0 && ms <= 999;
    }
}
