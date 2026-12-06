using System;
using System.Text;

namespace HttpProto;

[Serializable]
public class ProtoData_NoticeData
{
	public int noticeId;

	public byte ID;

	public long timestamp;

	public byte open_time;

	public byte type;

	public byte classify;

	public string title;

	public string subtitle;

	public string brief;

	public string banner;

	public ProtoData_NoticeItemData[] items;

	public void Decode()
	{
		try
		{
			if (!string.IsNullOrEmpty(title))
			{
				title = Encoding.UTF8.GetString(Convert.FromBase64String(title));
			}
			if (!string.IsNullOrEmpty(subtitle))
			{
				subtitle = Encoding.UTF8.GetString(Convert.FromBase64String(subtitle));
			}
			if (!string.IsNullOrEmpty(brief))
			{
				brief = Encoding.UTF8.GetString(Convert.FromBase64String(brief));
			}
			if (!string.IsNullOrEmpty(banner))
			{
				banner = Encoding.UTF8.GetString(Convert.FromBase64String(banner));
			}
			if (items == null)
			{
				return;
			}
			for (int i = 0; i < items.Length; i++)
			{
				ProtoData_NoticeItemData protoData_NoticeItemData = items[i];
				if (protoData_NoticeItemData != null)
				{
					if (!string.IsNullOrEmpty(protoData_NoticeItemData.title))
					{
						protoData_NoticeItemData.title = Encoding.UTF8.GetString(Convert.FromBase64String(protoData_NoticeItemData.title));
					}
					if (!string.IsNullOrEmpty(protoData_NoticeItemData.banner))
					{
						protoData_NoticeItemData.banner = Encoding.UTF8.GetString(Convert.FromBase64String(protoData_NoticeItemData.banner));
					}
					if (!string.IsNullOrEmpty(protoData_NoticeItemData.context))
					{
						protoData_NoticeItemData.context = Encoding.UTF8.GetString(Convert.FromBase64String(protoData_NoticeItemData.context));
					}
					if (!string.IsNullOrEmpty(protoData_NoticeItemData.endings))
					{
						protoData_NoticeItemData.endings = Encoding.UTF8.GetString(Convert.FromBase64String(protoData_NoticeItemData.endings));
					}
				}
			}
		}
		catch
		{
		}
	}

	public void Encode()
	{
		try
		{
			if (!string.IsNullOrEmpty(title))
			{
				title = Convert.ToBase64String(Encoding.UTF8.GetBytes(title));
			}
			if (!string.IsNullOrEmpty(subtitle))
			{
				subtitle = Convert.ToBase64String(Encoding.UTF8.GetBytes(subtitle));
			}
			if (!string.IsNullOrEmpty(brief))
			{
				brief = Convert.ToBase64String(Encoding.UTF8.GetBytes(brief));
			}
			if (!string.IsNullOrEmpty(banner))
			{
				banner = Convert.ToBase64String(Encoding.UTF8.GetBytes(banner));
			}
			if (items == null)
			{
				return;
			}
			for (int i = 0; i < items.Length; i++)
			{
				ProtoData_NoticeItemData protoData_NoticeItemData = items[i];
				if (protoData_NoticeItemData != null)
				{
					if (!string.IsNullOrEmpty(protoData_NoticeItemData.title))
					{
						protoData_NoticeItemData.title = Convert.ToBase64String(Encoding.UTF8.GetBytes(protoData_NoticeItemData.title));
					}
					if (!string.IsNullOrEmpty(protoData_NoticeItemData.banner))
					{
						protoData_NoticeItemData.banner = Convert.ToBase64String(Encoding.UTF8.GetBytes(protoData_NoticeItemData.banner));
					}
					if (!string.IsNullOrEmpty(protoData_NoticeItemData.context))
					{
						protoData_NoticeItemData.context = Convert.ToBase64String(Encoding.UTF8.GetBytes(protoData_NoticeItemData.context));
					}
					if (!string.IsNullOrEmpty(protoData_NoticeItemData.endings))
					{
						protoData_NoticeItemData.endings = Convert.ToBase64String(Encoding.UTF8.GetBytes(protoData_NoticeItemData.endings));
					}
				}
			}
		}
		catch
		{
		}
	}
}
