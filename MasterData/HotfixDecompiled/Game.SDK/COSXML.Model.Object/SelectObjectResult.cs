namespace COSXML.Model.Object
{
	public sealed class SelectObjectResult : CosResult
	{
		public sealed class Stat
		{
			public long BytesScanned;

			public long BytesProcessed;

			public long BytesReturned;

			public override string ToString()
			{
				return $"BytesScanned:{BytesScanned}, BytesProcessed:{BytesProcessed}, BytesReturned:{BytesReturned}";
			}
		}

		public string searchContent;

		public string outputFilePath;

		public Stat stat;

		private OnProgressCallback progressCallback;

		internal override void ExternInfo(CosRequest cosRequest)
		{
			base.ExternInfo(cosRequest);
			outputFilePath = ((SelectObjectRequest)cosRequest).outputFilePath;
			progressCallback = ((SelectObjectRequest)cosRequest).progressCallback;
		}

		internal override void ParseResponseBody(Stream inputStream, string contentType, long contentLength)
		{
			Stream stream = ((outputFilePath == null) ? ((Stream)new MemoryStream()) : ((Stream)new FileStream(outputFilePath, FileMode.Create)));
			using (stream)
			{
				byte[] array = new byte[4];
				while (true)
				{
					TryRead(inputStream, array, 0, 4);
					long num = Bytes4ToInt(array);
					TryRead(inputStream, array, 0, 4);
					long num2 = Bytes4ToInt(array);
					TryRead(inputStream, array, 0, 4);
					Bytes4ToInt(array);
					Dictionary<string, string> dictionary = new Dictionary<string, string>();
					long num3 = num2;
					while (num3 > 0)
					{
						TryRead(inputStream, array, 0, 1);
						int num4 = Bytes1ToInt(array);
						byte[] array2 = new byte[num4];
						TryRead(inputStream, array2, 0, num4);
						string key = Bytes2stringUTF8(array2);
						inputStream.ReadByte();
						TryRead(inputStream, array, 0, 2);
						int num5 = Bytes2ToInt(array);
						byte[] array3 = new byte[num5];
						TryRead(inputStream, array3, 0, num5);
						string value = Bytes2stringUTF8(array3);
						if (dictionary.ContainsKey(key))
						{
							dictionary.Remove(key);
						}
						dictionary.Add(key, value);
						num3 -= 1 + num4 + 3 + num5;
					}
					long num6 = num - num2 - 16;
					dictionary.TryGetValue(":message-type", out var value2);
					dictionary.TryGetValue(":event-type", out var value3);
					bool flag = false;
					if ("event".Equals(value2))
					{
						switch (value3)
						{
						case "Records":
						{
							int i = 0;
							byte[] array4 = new byte[1024];
							int num7;
							for (; num6 > i; i += num7)
							{
								int count = (int)Math.Min(num6 - i, 1024L);
								num7 = TryRead(inputStream, array4, 0, count);
								stream.Write(array4, 0, num7);
							}
							break;
						}
						case "Progress":
						{
							byte[] array4 = new byte[num6];
							TryRead(inputStream, array4, 0, (int)num6);
							Stat stat = ParseStatsBody(array4);
							progressCallback(stat.BytesProcessed, stat.BytesScanned);
							break;
						}
						case "Cont":
						{
							byte[] array4 = new byte[num6];
							TryRead(inputStream, array4, 0, (int)num6);
							break;
						}
						case "Stats":
						{
							byte[] array4 = new byte[num6];
							TryRead(inputStream, array4, 0, (int)num6);
							this.stat = ParseStatsBody(array4);
							break;
						}
						default:
							flag = true;
							break;
						}
					}
					else if ("error".Equals(value2))
					{
						string value4 = null;
						string value5 = null;
						dictionary.TryGetValue(":error-code", out value4);
						dictionary.TryGetValue(":error-message", out value5);
						throw new IOException($"search error happends with code :{value4} and message: {value5}");
					}
					if (flag)
					{
						break;
					}
					TryRead(inputStream, array, 0, 4);
					Bytes4ToInt(array);
				}
				if (outputFilePath == null)
				{
					stream.Position = 0L;
					searchContent = ReadToString(stream);
				}
			}
		}

		private int TryRead(Stream inputStream, byte[] buffer, int offset, int count)
		{
			int num = 0;
			int num2 = 10;
			int num3 = count;
			while (num3 > 0 && num2 > 0 && inputStream.CanRead)
			{
				num2--;
				num = inputStream.Read(buffer, count - num3, num3);
				num3 -= num;
			}
			if (num3 > 0)
			{
				throw new IOException("input stream is end unexpectly !");
			}
			return count - num3;
		}

		private Stat ParseStatsBody(byte[] body)
		{
			XmlReader xmlReader = XmlReader.Create(new MemoryStream(body));
			Stat stat = new Stat();
			try
			{
				while (xmlReader.Read())
				{
					if (xmlReader.NodeType == XmlNodeType.Element)
					{
						if ("BytesScanned".Equals(xmlReader.Name, StringComparison.OrdinalIgnoreCase))
						{
							xmlReader.Read();
							stat.BytesScanned = Convert.ToInt64(xmlReader.Value);
						}
						else if ("BytesProcessed".Equals(xmlReader.Name, StringComparison.OrdinalIgnoreCase))
						{
							xmlReader.Read();
							stat.BytesProcessed = Convert.ToInt64(xmlReader.Value);
						}
						else if ("BytesReturned".Equals(xmlReader.Name, StringComparison.OrdinalIgnoreCase))
						{
							xmlReader.Read();
							stat.BytesReturned = Convert.ToInt64(xmlReader.Value);
						}
					}
				}
			}
			catch (XmlException ex)
			{
				Console.WriteLine(ex.StackTrace);
			}
			return stat;
		}

		private string ReadToString(Stream inputStream)
		{
			string text = null;
			using StreamReader streamReader = new StreamReader(inputStream);
			return streamReader.ReadToEnd();
		}

		private string Bytes2stringUTF8(byte[] data)
		{
			return Encoding.UTF8.GetString(data);
		}

		private int Bytes2ToInt(byte[] data)
		{
			return ((data[0] & 0xFF) << 8) | (data[1] & 0xFF);
		}

		private int Bytes1ToInt(byte[] data)
		{
			return data[0] & 0xFF;
		}

		private long Bytes4ToInt(byte[] data)
		{
			return ((data[0] & 0xFF) << 24) | ((data[1] & 0xFF) << 16) | ((data[2] & 0xFF) << 8) | (data[3] & 0xFF);
		}
	}
}
