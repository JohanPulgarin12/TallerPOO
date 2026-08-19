using Backend;
using System;
using Xunit;

namespace TallerPOO.Tests
{
    public class TimeTests
    {
        [Fact]
        public void Add_BasicSum_ReturnsExpected()
        {
            var t1 = new Time(1, 30, 0, 0);
            var t2 = new Time(2, 45, 15, 250);

            var res = t1.Add(t2);

            Assert.Equal(4, res.Hour);
            Assert.Equal(15, res.Minute);
            Assert.Equal(15, res.Second);
            Assert.Equal(250, res.Milisecond);
        }

        [Fact]
        public void Add_WrapsOverMidnight_ReturnsNormalized()
        {
            var t1 = new Time(23, 30, 0, 0);
            var t2 = new Time(1, 45, 0, 0);

            var res = t1.Add(t2);

            Assert.Equal(1, res.Hour);
            Assert.Equal(15, res.Minute);
            Assert.Equal(0, res.Second);
            Assert.Equal(0, res.Milisecond);
        }

        [Fact]
        public void Add_Exact24Hours_ResultsZero()
        {
            var t1 = new Time(12, 0, 0, 0);
            var t2 = new Time(12, 0, 0, 0);

            var res = t1.Add(t2);

            Assert.Equal(0, res.Hour);
            Assert.Equal(0, res.Minute);
            Assert.Equal(0, res.Second);
            Assert.Equal(0, res.Milisecond);
        }

        [Fact]
        public void Add_MillisecondsCarryOver()
        {
            var t1 = new Time(0, 0, 0, 900);
            var t2 = new Time(0, 0, 0, 200);

            var res = t1.Add(t2);

            Assert.Equal(0, res.Hour);
            Assert.Equal(0, res.Minute);
            Assert.Equal(1, res.Second);
            Assert.Equal(100, res.Milisecond);
        }

        [Fact]
        public void Add_Null_Throws()
        {
            var t1 = new Time(1, 0, 0, 0);
            Assert.Throws<ArgumentNullException>(() => t1.Add(null));
        }

        [Fact]
        public void Add_Limits_MaxValues()
        {
            var t1 = new Time(23, 59, 59, 999);
            var t2 = new Time(23, 59, 59, 999);

            var res = t1.Add(t2);

            // (23:59:59.999 * 2) = 47:59:59.998 -> modulo 24h = 23:59:59.998
            Assert.Equal(23, res.Hour);
            Assert.Equal(59, res.Minute);
            Assert.Equal(59, res.Second);
            Assert.Equal(998, res.Milisecond);
        }

        [Fact]
        public void Add_ZeroPlusZero_ReturnsZero()
        {
            var t1 = new Time(0,0,0,0);
            var t2 = new Time(0,0,0,0);

            var res = t1.Add(t2);

            Assert.Equal(0, res.Hour);
            Assert.Equal(0, res.Minute);
            Assert.Equal(0, res.Second);
            Assert.Equal(0, res.Milisecond);
        }

        [Fact]
        public void ToMinutes_Basic_ReturnsExpected()
        {
            var t = new Time(2, 30, 15, 0);
            Assert.Equal(150, t.ToMinutes());
        }

        [Fact]
        public void ToSeconds_Basic_ReturnsExpected()
        {
            var t = new Time(1, 1, 1, 0);
            Assert.Equal(3661, t.ToSeconds());
        }

        [Fact]
        public void ToMiliseconds_Basic_ReturnsExpected()
        {
            var t1 = new Time(0, 0, 1, 500);
            Assert.Equal(1500, t1.ToMiliseconds());

            var t2 = new Time(1, 0, 0, 0);
            Assert.Equal(3600_000, t2.ToMiliseconds());
        }

        [Fact]
        public void ToString_13h_FormatsAsPM()
        {
            var t = new Time(13, 1, 2, 3);
            Assert.Equal("01:01:02.003 PM", t.ToString());
        }

        [Fact]
        public void ToString_12h_FormatsAccordingToImplementation()
        {
            var t = new Time(12, 0, 0, 0);
            Assert.Equal("12:00:00.000 AM", t.ToString());
        }

        [Fact]
        public void ToString_Midnight_FormatsAsAM()
        {
            var t = new Time(0, 0, 0, 0);
            Assert.Equal("00:00:00.000 AM", t.ToString());
        }
    }
}
