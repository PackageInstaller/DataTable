using UnityEngine;

public class LevelEditTool : MonoBehaviour
{
	public static KDJLDLBJPBK Instance;

	[SerializeField]
	public uint levelID;

	[SerializeField]
	public uint UploadlevelID;

	[SerializeField]
	public string UploadServer;

	[SerializeField]
	public string UploadIp = "192.168.10.48";

	[SerializeField]
	public int OptionIndex;

	[SerializeField]
	public uint[] birthPoints = new uint[0];

	[SerializeField]
	public int numOfPoint;

	[SerializeField]
	public bool IsDarkData;

	[SerializeField]
	public uint DarkID;

	[SerializeField]
	public uint DarkRoomID;
}
