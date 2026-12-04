using System.Collections.Generic;

namespace Model;

public class CarouselPictureInfo
{
	public int Id { get; set; }

	public int Order { get; set; }

	public long StartTime { get; set; }

	public long EndTime { get; set; }

	public string Image { get; set; }

	public int JumpType { get; set; }

	public string JumpId { get; set; }

	public string JumpId2 { get; set; }

	public string Name { get; set; }

	public string WhiteList { get; set; }

	public List<int> Tag { get; set; }

	public Dictionary<string, string> Content { get; set; }
}
