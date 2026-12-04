using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class CfgScene
{
	private string _LoadingBg_fullPath;

	private string _MapBackground_fullPath;

	public int Id { get; private set; }

	private string Remark { get; set; }

	public string SceneName { get; private set; }

	public bool UseSpeAssetAtNight { get; private set; }

	public string NavMesh { get; private set; }

	public int DefaultTime { get; private set; }

	public float DefaultRamp { get; private set; }

	public IReadOnlyList<int> BgmAudioId { get; private set; }

	public int DefaultGround { get; private set; }

	public int DefaultCamera { get; private set; }

	public bool BlockLoad { get; private set; }

	public int BlockCountX { get; private set; }

	public int BlockCountZ { get; private set; }

	public IReadOnlyList<float> BlockOffset { get; private set; }

	public string MapBackground { get; private set; }

	public IReadOnlyList<float> MapBGOffset { get; private set; }

	public int MapRotation { get; private set; }

	public float MapDefaultScale { get; private set; }

	public string LoadingBg { get; private set; }

	public string LoadingBg_fullPath => _LoadingBg_fullPath ?? (_LoadingBg_fullPath = "Res/05_Images/Texture/UIBackground/UILoadingBG/" + LoadingBg);

	public string MapBackground_fullPath => _MapBackground_fullPath ?? (_MapBackground_fullPath = "Res/03_Prefabs/UI/Map/" + MapBackground + ".prefab");

	private CfgScene(ByteBuf _buf, _TbCommonScene _commonData)
	{
		Id = _buf.ReadInt();
		Remark = _buf.ReadString();
		int index = _buf.ReadInt() - 1;
		SceneName = _commonData._field0.get_Item(index);
		UseSpeAssetAtNight = _buf.ReadBool();
		int index2 = _buf.ReadInt() - 1;
		NavMesh = _commonData._field1.get_Item(index2);
		DefaultTime = _buf.ReadInt();
		DefaultRamp = _buf.ReadFloat();
		int index3 = _buf.ReadInt() - 1;
		BgmAudioId = _commonData._field2.get_Item(index3);
		DefaultGround = _buf.ReadInt();
		DefaultCamera = _buf.ReadInt();
		BlockLoad = _buf.ReadBool();
		BlockCountX = _buf.ReadInt();
		BlockCountZ = _buf.ReadInt();
		int index4 = _buf.ReadInt() - 1;
		BlockOffset = _commonData._field3.get_Item(index4);
		int index5 = _buf.ReadInt() - 1;
		MapBackground = _commonData._field4.get_Item(index5);
		int index6 = _buf.ReadInt() - 1;
		MapBGOffset = _commonData._field5.get_Item(index6);
		MapRotation = _buf.ReadInt();
		MapDefaultScale = _buf.ReadFloat();
		int index7 = _buf.ReadInt() - 1;
		LoadingBg = _commonData._field6.get_Item(index7);
	}

	internal static CfgScene DeserializeCfgScene(ByteBuf _buf, _TbCommonScene _commonData)
	{
		return new CfgScene(_buf, _commonData);
	}
}
