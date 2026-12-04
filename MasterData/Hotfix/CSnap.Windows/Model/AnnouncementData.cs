using System.Collections.Generic;

namespace Model;

public struct AnnouncementData
{
	public string name;

	public FileType type;

	public int order;

	public string title;

	public string titleImage;

	public string imageContent;

	public List<ContentGroup> contentGroup;

	public int jumpId;

	public int jumpId2;

	public int JumpType;

	public long time;

	public string language;

	public AnnouncementType announcementType;

	public long duration_start_time;

	public long duration_end_time;
}
