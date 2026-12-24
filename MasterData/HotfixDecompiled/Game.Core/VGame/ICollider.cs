namespace VGame
{
	public interface ICollider
	{
		int ColliderType { get; set; }

		TSVector Center { get; set; }

		TSVector Size { get; set; }

		FP Radius { get; set; }

		TSQuaternion Rotation { get; set; }
	}
}
