namespace GCloud.MSDK
{
	public class MSDKLBSIPInfoRet : MSDKBaseRet
	{
		private string country;

		private int countryCode;

		private string province;

		private int provinceCode;

		private string city;

		private int cityCode;

		private long timestamp;

		private bool isByHeader;

		[JsonProp("country")]
		public string Country
		{
			get
			{
				return country;
			}
			set
			{
				country = value;
			}
		}

		[JsonProp("country_no")]
		public int CountryCode
		{
			get
			{
				return countryCode;
			}
			set
			{
				countryCode = value;
			}
		}

		[JsonProp("province")]
		public string Province
		{
			get
			{
				return province;
			}
			set
			{
				province = value;
			}
		}

		[JsonProp("province_no")]
		public int ProvinceCode
		{
			get
			{
				return provinceCode;
			}
			set
			{
				provinceCode = value;
			}
		}

		[JsonProp("city")]
		public string City
		{
			get
			{
				return city;
			}
			set
			{
				city = value;
			}
		}

		[JsonProp("city_no")]
		public int CityCode
		{
			get
			{
				return cityCode;
			}
			set
			{
				cityCode = value;
			}
		}

		[JsonProp("timestamp")]
		public long TimeStamp
		{
			get
			{
				return timestamp;
			}
			set
			{
				timestamp = value;
			}
		}

		[JsonProp("is_query_by_request_header")]
		public bool IsByHeader
		{
			get
			{
				return isByHeader;
			}
			set
			{
				isByHeader = value;
			}
		}

		public MSDKLBSIPInfoRet()
		{
		}

		public MSDKLBSIPInfoRet(string param)
			: base(param)
		{
		}

		public MSDKLBSIPInfoRet(object json)
			: base(json)
		{
		}
	}
}
