using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace APIVerve.API.MoonPosition
{
    /// <summary>
    /// Query options for the Moon Position API
    /// </summary>
    public class MoonPositionQueryOptions
    {
        /// <summary>
        /// The latitude of the location
        /// </summary>
        [JsonProperty("lat")]
        public double Lat { get; set; }

        /// <summary>
        /// The longitude of the location
        /// </summary>
        [JsonProperty("lon")]
        public double Lon { get; set; }

        /// <summary>
        /// The date to get the moon position data for (MM-DD-YYYY or YYYY-MM-DD). An ISO date-time such as 2026-06-21T21:00:00 is also accepted and supplies the time; with Z or an offset it is read as that exact instant. Years 1700 to 2300 are supported
        /// </summary>
        [JsonProperty("date")]
        public string Date { get; set; }

        /// <summary>
        /// The time of day for the calculation (HH:mm, 24-hour; HH:mm:ss and 12-hour times such as 9:00 PM are also accepted, seconds are ignored). Defaults to 00:00 if not provided
        /// </summary>
        [JsonProperty("time")]
        public string Time { get; set; }

        /// <summary>
        /// IANA timezone name the date and time are given in. Defaults to the timezone of the supplied coordinates
        /// </summary>
        [JsonProperty("timezone")]
        public string Timezone { get; set; }
    }
}
