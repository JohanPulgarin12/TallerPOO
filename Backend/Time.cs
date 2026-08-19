namespace Backend
{
    public class Time
    {
        #region Constructors

        public Time()
        {
            _hour = 0;
            _minute = 0;
            _second = 0;
            _milisecond = 0;
        }

        public Time(int hour)
        {
            _hour = hour;
            _minute = 0;
            _second = 0;
            _milisecond = 0;
        }

        public Time(int hour, int minute)
        {
            _hour = hour;
            _minute = minute;
            _second = 0;
            _milisecond = 0;
        }

        public Time(int hour, int minute, int second)
        {
            _hour = hour;
            _minute = minute;
            _second = second;
            _milisecond = 0;
        }

        public Time(int hour, int minute, int second, int milisecond)
        {
            _hour = hour;
            _minute = minute;
            _second = second;
            _milisecond = milisecond;
        }

        #endregion

        #region Properties

        private int _hour { get; set; }
        private int _minute { get; set; }
        private int _second { get; set; }
        private int _milisecond { get; set; }

        #endregion

        #region Public methods

        public int Hour
        {
            get => _hour;
            set => _hour = ValidHour(value);
        }

        public int Minute
        {
            get => _minute;
            set => _minute = ValidMinute(value);
        }

        public int Second
        {
            get => _second;
            set => _second = ValidSecond(value);
        }

        public int Milisecond
        {
            get => _milisecond;
            set => _milisecond = ValidMilisecond(value);
        }

        public Time Add(Time time)
        {
            if (time is null)
                throw new ArgumentNullException(nameof(time));

            const int MsPerDay = 24 * 3600 * 1000;

            long total = (long)ToMiliseconds() + time.ToMiliseconds();

            total %= MsPerDay;
            if (total < 0)
                total += MsPerDay;

            int milisecond = (int)(total % 1000);
            long totalSeconds = total / 1000;
            int second = (int)(totalSeconds % 60);
            long totalMinutes = totalSeconds / 60;
            int minute = (int)(totalMinutes % 60);
            int hour = (int)((totalMinutes / 60) % 24);

            if (milisecond < 0) milisecond = 0;
            else if (milisecond > 999) milisecond = milisecond % 1000;

            if (second < 0) second = 0;
            else if (second > 59) second = second % 60;

            if (minute < 0) minute = 0;
            else if (minute > 59) minute = minute % 60;

            if (hour < 0) hour = 0;
            else if (hour > 23) hour = hour % 24;

            return new Time(hour, minute, second, milisecond);
        }

        public bool IsOtherDay(Time time)
        {
            return Add(time).Hour < Hour;
        }

        public override string ToString()
        {
            int hour = Hour;
            string meridian = "AM";

            if (hour > 12)
            {
                hour %= 12;
                meridian = "PM";
            }

            return $"{hour:D2}:{Minute:D2}:{Second:D2}.{Milisecond:D3} {meridian}";
        }

        public int ToMinutes() => _hour * 60 + _minute;
        public int ToSeconds() => _hour * 3600 + _minute * 60 + _second;
        public int ToMiliseconds() => ((_hour * 3600) + (_minute * 60) + _second) * 1000 + _milisecond;

        #endregion

        #region Private methods

        private int ValidHour(int hour)
        {
            if (hour < 0 && hour > 23)
                throw new ArgumentException($"The hour {hour} is not valid");
            return hour;
        }

        private int ValidMinute(int minute)
        {
            if (minute < 0 && minute > 59)
                throw new ArgumentException($"The minute {minute} is not valid");
            return minute;
        }

        private int ValidSecond(int second)
        {
            if (second < 0 && second > 59)
                throw new ArgumentException($"The second {second} is not valid");
            return second;
        }

        private int ValidMilisecond(int milisecond)
        {
            if (milisecond < 0 && milisecond > 999)
                throw new ArgumentException($"The milisecond {milisecond} is not valid");
            return milisecond;
        }

        #endregion
    }
}
