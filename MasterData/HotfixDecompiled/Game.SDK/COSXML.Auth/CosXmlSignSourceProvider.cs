namespace COSXML.Auth
{
	public sealed class CosXmlSignSourceProvider : IQCloudSignSource
	{
		private List<string> parameterKeysToSign;

		private List<string> headerKeysToSign;

		private string signTime;

		private string headerList;

		private string parameterList;

		public OnGetSign onGetSign;

		public CosXmlSignSourceProvider()
		{
			parameterKeysToSign = new List<string>();
			headerKeysToSign = new List<string>();
		}

		public void AddParameterKey(string key)
		{
			if (key != null && !parameterKeysToSign.Contains(key))
			{
				parameterKeysToSign.Add(key);
			}
		}

		public void AddParameterKeys(List<string> keys)
		{
			if (keys == null)
			{
				return;
			}
			foreach (string key in keys)
			{
				if (!parameterKeysToSign.Contains(key))
				{
					parameterKeysToSign.Add(key.ToLower());
				}
			}
		}

		public void AddHeaderKey(string key)
		{
			if (key != null && !headerKeysToSign.Contains(key))
			{
				headerKeysToSign.Add(key);
			}
		}

		public void RemoveHeaderKey(string key)
		{
			if (key != null)
			{
				headerKeysToSign.Remove(key);
			}
		}

		public void AddHeaderKeys(List<string> keys)
		{
			if (keys == null)
			{
				return;
			}
			foreach (string key in keys)
			{
				if (!headerKeysToSign.Contains(key))
				{
					headerKeysToSign.Add(key.ToLower());
				}
			}
		}

		public void SetSignTime(string signTime)
		{
			if (signTime != null)
			{
				this.signTime = signTime;
			}
		}

		public void SetSignTime(long signStartTime, long duration)
		{
			signTime = $"{signStartTime};{signStartTime + duration}";
		}

		public string GetSignTime()
		{
			return signTime;
		}

		public string GetHeaderList()
		{
			return headerList;
		}

		public string GetParameterList()
		{
			return parameterList;
		}

		public string Source(Request request)
		{
			Dictionary<string, string> headers = request.Headers;
			Dictionary<string, string> dictionary = new Dictionary<string, string>(headers.Count);
			foreach (KeyValuePair<string, string> item in headers)
			{
				dictionary.Add(item.Key.ToLower(), item.Value);
			}
			dictionary.Add("host", request.Host);
			if (headerKeysToSign.Contains("content-length"))
			{
				try
				{
					long num = 0L;
					if (request.Body != null)
					{
						num = request.Body.ContentLength;
					}
					if (num > 0)
					{
						dictionary.Add("content-length", num.ToString());
					}
				}
				catch (Exception)
				{
				}
			}
			Dictionary<string, string> queryParameters = request.Url.GetQueryParameters();
			Dictionary<string, string> dictionary2 = new Dictionary<string, string>(queryParameters.Count);
			foreach (KeyValuePair<string, string> item2 in queryParameters)
			{
				dictionary2.Add(item2.Key.ToLower(), item2.Value);
			}
			string path = URLEncodeUtils.Decode(request.Url.Path);
			return GenerateSource(request.Method, path, dictionary2, dictionary);
		}

		public string GenerateSource(string method, string path, Dictionary<string, string> queryParameters, Dictionary<string, string> headers)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(method.ToLower()).Append('\n');
			stringBuilder.Append(path).Append('\n');
			string text = CheckHeaders(headers);
			string text2 = CheckParameters(queryParameters);
			if (text2 != null)
			{
				stringBuilder.Append(text2);
			}
			stringBuilder.Append('\n');
			if (text != null)
			{
				stringBuilder.Append(text);
			}
			stringBuilder.Append('\n');
			StringBuilder stringBuilder2 = new StringBuilder();
			stringBuilder2.Append("sha1").Append('\n');
			stringBuilder2.Append(signTime).Append('\n');
			stringBuilder2.Append(DigestUtils.GetSha1ToHexString(stringBuilder.ToString(), Encoding.UTF8)).Append('\n');
			return stringBuilder2.ToString();
		}

		public string CheckHeaders(Dictionary<string, string> sourceHeaders)
		{
			if (sourceHeaders == null)
			{
				return null;
			}
			List<string> list = new List<string>(headerKeysToSign);
			LowerAndSort(list);
			string[] array = Calculate(list, sourceHeaders, isNeedEncode: true);
			if (array != null)
			{
				headerList = array[1];
				return array[0];
			}
			return null;
		}

		public string CheckParameters(Dictionary<string, string> sourceQueryParameters)
		{
			if (sourceQueryParameters == null)
			{
				return null;
			}
			List<string> list = new List<string>(parameterKeysToSign);
			LowerAndSort(list);
			string[] array = Calculate(list, sourceQueryParameters, isNeedEncode: false);
			if (array != null)
			{
				parameterList = array[1];
				return array[0];
			}
			return null;
		}

		public string[] Calculate(List<string> keys, Dictionary<string, string> dict, bool isNeedEncode)
		{
			StringBuilder stringBuilder = new StringBuilder();
			StringBuilder stringBuilder2 = new StringBuilder();
			foreach (string key in keys)
			{
				if (!dict.ContainsKey(key))
				{
					continue;
				}
				string text = dict[key];
				if (text != null)
				{
					if (isNeedEncode)
					{
						stringBuilder.Append(key).Append('=').Append(URLEncodeUtils.Encode(text))
							.Append('&');
					}
					else
					{
						stringBuilder.Append(key).Append('=').Append(text)
							.Append('&');
					}
					stringBuilder2.Append(key).Append(';');
				}
				else
				{
					stringBuilder.Append(key).Append('=').Append('&');
					stringBuilder2.Append(key).Append(';');
				}
			}
			string text2 = stringBuilder.ToString();
			string text3 = stringBuilder2.ToString();
			if (text2.EndsWith("&", StringComparison.OrdinalIgnoreCase))
			{
				text2 = text2.Substring(0, text2.Length - 1);
				text3 = text3.Substring(0, text3.Length - 1);
				return new string[2] { text2, text3 };
			}
			return null;
		}

		public void LowerAndSort(List<string> list)
		{
			if (list != null)
			{
				int i = 0;
				for (int count = list.Count; i < count; i++)
				{
					list[i] = list[i].ToLower();
				}
				list.Sort((string strA, string strB) => StringUtils.Compare(strA, strB, ignoreCase: false));
			}
		}
	}
}
