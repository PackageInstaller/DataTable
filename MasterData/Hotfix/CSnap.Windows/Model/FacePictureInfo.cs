namespace Model;

public class FacePictureInfo
{
	public int Id { get; set; }

	public int Order { get; set; }

	public long StartTime { get; set; }

	public long EndTime { get; set; }

	public int Frequency { get; set; }

	public string Image { get; set; }

	public int JumpType { get; set; }

	public string JumpId { get; set; }

	public string JumpId2 { get; set; }

	public string Name { get; set; }

	public string WhiteList { get; set; }

	public int Level { get; set; }
}
