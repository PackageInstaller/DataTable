[ProtoContract]
public class LogTrackFile
{
	[ProtoMember(1)]
	public int errorFrameIndex;

	[ProtoMember(2)]
	public string saveDateTime;

	[ProtoMember(3)]
	public List<LogTrackFrame> frames = new List<LogTrackFrame>();

	public static LogTrackFile Open(string path)
	{
		LogTrackFile result = null;
		if (File.Exists(path))
		{
			try
			{
				byte[] buffer = File.ReadAllBytes(path);
				using (MemoryStream stream = new MemoryStream(buffer))
				{
					using GZipStream gZipStream = new GZipStream(stream, CompressionMode.Decompress);
					using MemoryStream memoryStream = new MemoryStream();
					gZipStream.CopyTo(memoryStream);
					buffer = memoryStream.ToArray();
				}
				result = PBSerializer.NDeserialize<LogTrackFile>(buffer);
			}
			catch (Exception ex)
			{
				Debuger.LogError("文件打开失败:{0},{1}", path, ex.Message);
			}
		}
		else
		{
			Debuger.LogError("文件不存在:{0}", path);
		}
		return result;
	}

	public void Save(string path)
	{
		byte[] array = PBSerializer.NSerialize(this);
		using (MemoryStream memoryStream = new MemoryStream())
		{
			using (GZipStream destination = new GZipStream(memoryStream, CompressionMode.Compress))
			{
				using MemoryStream memoryStream2 = new MemoryStream(array);
				memoryStream2.CopyTo(destination);
			}
			array = memoryStream.ToArray();
		}
		try
		{
			File.WriteAllBytes(path, array);
		}
		catch (Exception ex)
		{
			Debuger.LogError("文件写入失败：{0},{1}", path, ex.Message);
		}
	}

	public void SaveAsText(string path, LogTrackPdbFile pdb)
	{
		int num = 0;
		string text = "";
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < frames.Count; i++)
		{
			LogTrackFrame logTrackFrame = frames[i];
			num = logTrackFrame.frameIndex;
			stringBuilder.AppendLine("======================================================");
			stringBuilder.AppendFormat("#{0} [H] [EnterFrame]\n", num);
			stringBuilder.AppendLine("------------------------------------------------------");
			List<ushort> items = logTrackFrame.items;
			List<int> args = logTrackFrame.args;
			int num2 = 0;
			int num3 = 0;
			try
			{
				for (int j = 0; j < items.Count; j++)
				{
					ushort num4 = items[j];
					int hash = num4 >> 3;
					LogTrackPdbItem item = pdb.GetItem(hash);
					num3 = num4 & 7;
					List<int> range = args.GetRange(num2, num3);
					num2 += num3;
					text = "";
					for (int k = 0; k < range.Count; k++)
					{
						text += range[k];
						if (k < range.Count - 1)
						{
							text += ",";
						}
					}
					stringBuilder.AppendFormat("#{0} [H] {1},line:{2},{3}({4})\n", num, item.file, item.line, item.dbgStr, text);
				}
			}
			catch (Exception ex)
			{
				Debuger.LogError("文件解析出错：{0},{1}", path, ex.Message);
			}
			stringBuilder.AppendLine("======================================================");
		}
		try
		{
			File.WriteAllText(path, stringBuilder.ToString());
		}
		catch (Exception ex2)
		{
			Debuger.LogError("文件写入失败：{0},{1}", path, ex2.Message);
		}
	}

	internal void Flush()
	{
		for (int i = 0; i < frames.Count; i++)
		{
			LogTrackFrame logTrackFrame = frames[i];
			logTrackFrame.items = logTrackFrame.items_internal.ToList();
			logTrackFrame.args = logTrackFrame.args_internal.ToList();
		}
	}
}
