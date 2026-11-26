using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDWorldCamera
{
	public int rowOffset;

	public int id => TDBaseTable<TDWorldCameraTable, TDWorldCamera, int>.GetInstance().GetInt(rowOffset, 0);

	public string targetOffset => TDBaseTable<TDWorldCameraTable, TDWorldCamera, int>.GetInstance().GetVString(rowOffset, 1).value;

	public VString targetOffsetVStr => TDBaseTable<TDWorldCameraTable, TDWorldCamera, int>.GetInstance().GetVString(rowOffset, 1);

	public string lookAtOffset => TDBaseTable<TDWorldCameraTable, TDWorldCamera, int>.GetInstance().GetVString(rowOffset, 2).value;

	public VString lookAtOffsetVStr => TDBaseTable<TDWorldCameraTable, TDWorldCamera, int>.GetInstance().GetVString(rowOffset, 2);

	public List<int> cameraDirType => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDWorldCameraTable, TDWorldCamera, int>.GetInstance().GetVString(rowOffset, 3));

	public string cameraDirOffset => TDBaseTable<TDWorldCameraTable, TDWorldCamera, int>.GetInstance().GetVString(rowOffset, 4).value;

	public VString cameraDirOffsetVStr => TDBaseTable<TDWorldCameraTable, TDWorldCamera, int>.GetInstance().GetVString(rowOffset, 4);

	public List<float> sight => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDWorldCameraTable, TDWorldCamera, int>.GetInstance().GetVString(rowOffset, 5));

	public List<float> fov => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDWorldCameraTable, TDWorldCamera, int>.GetInstance().GetVString(rowOffset, 6));

	public List<int> blendStyle => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDWorldCameraTable, TDWorldCamera, int>.GetInstance().GetVString(rowOffset, 7));

	public List<float> enterBlendTime => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDWorldCameraTable, TDWorldCamera, int>.GetInstance().GetVString(rowOffset, 8));

	public List<float> exitBlendTime => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDWorldCameraTable, TDWorldCamera, int>.GetInstance().GetVString(rowOffset, 9));

	public List<float> waitTime => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDWorldCameraTable, TDWorldCamera, int>.GetInstance().GetVString(rowOffset, 10));

	public List<int> shakeType => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDWorldCameraTable, TDWorldCamera, int>.GetInstance().GetVString(rowOffset, 11));

	public List<float> shakeStartTime => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDWorldCameraTable, TDWorldCamera, int>.GetInstance().GetVString(rowOffset, 12));

	public List<float> shakeTime => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDWorldCameraTable, TDWorldCamera, int>.GetInstance().GetVString(rowOffset, 13));

	public List<float> shakeRange => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDWorldCameraTable, TDWorldCamera, int>.GetInstance().GetVString(rowOffset, 14));

	public List<float> frequency => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDWorldCameraTable, TDWorldCamera, int>.GetInstance().GetVString(rowOffset, 15));

	public string positionShakeRange => TDBaseTable<TDWorldCameraTable, TDWorldCamera, int>.GetInstance().GetVString(rowOffset, 16).value;

	public VString positionShakeRangeVStr => TDBaseTable<TDWorldCameraTable, TDWorldCamera, int>.GetInstance().GetVString(rowOffset, 16);

	public string positionFrequency => TDBaseTable<TDWorldCameraTable, TDWorldCamera, int>.GetInstance().GetVString(rowOffset, 17).value;

	public VString positionFrequencyVStr => TDBaseTable<TDWorldCameraTable, TDWorldCamera, int>.GetInstance().GetVString(rowOffset, 17);

	public string rotationShakeRange => TDBaseTable<TDWorldCameraTable, TDWorldCamera, int>.GetInstance().GetVString(rowOffset, 18).value;

	public VString rotationShakeRangeVStr => TDBaseTable<TDWorldCameraTable, TDWorldCamera, int>.GetInstance().GetVString(rowOffset, 18);

	public string rotationFrequency => TDBaseTable<TDWorldCameraTable, TDWorldCamera, int>.GetInstance().GetVString(rowOffset, 19).value;

	public VString rotationFrequencyVStr => TDBaseTable<TDWorldCameraTable, TDWorldCamera, int>.GetInstance().GetVString(rowOffset, 19);

	public string offset => TDBaseTable<TDWorldCameraTable, TDWorldCamera, int>.GetInstance().GetVString(rowOffset, 20).value;

	public VString offsetVStr => TDBaseTable<TDWorldCameraTable, TDWorldCamera, int>.GetInstance().GetVString(rowOffset, 20);

	public List<float> fadeOut => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDWorldCameraTable, TDWorldCamera, int>.GetInstance().GetVString(rowOffset, 21));

	public List<float> damping => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDWorldCameraTable, TDWorldCamera, int>.GetInstance().GetVString(rowOffset, 22));

	public List<float> blurStartTime => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDWorldCameraTable, TDWorldCamera, int>.GetInstance().GetVString(rowOffset, 23));

	public List<float> blurTime => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDWorldCameraTable, TDWorldCamera, int>.GetInstance().GetVString(rowOffset, 24));

	public List<float> focusDistance => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDWorldCameraTable, TDWorldCamera, int>.GetInstance().GetVString(rowOffset, 25));

	public List<float> blurStrength => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDWorldCameraTable, TDWorldCamera, int>.GetInstance().GetVString(rowOffset, 26));

	public List<int> cameraType => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDWorldCameraTable, TDWorldCamera, int>.GetInstance().GetVString(rowOffset, 27));

	public string cameraFreeParameters => TDBaseTable<TDWorldCameraTable, TDWorldCamera, int>.GetInstance().GetVString(rowOffset, 28).value;

	public VString cameraFreeParametersVStr => TDBaseTable<TDWorldCameraTable, TDWorldCamera, int>.GetInstance().GetVString(rowOffset, 28);

	public int lookAtTargetMode => TDBaseTable<TDWorldCameraTable, TDWorldCamera, int>.GetInstance().GetInt(rowOffset, 29);

	public int dollyTrackId => TDBaseTable<TDWorldCameraTable, TDWorldCamera, int>.GetInstance().GetInt(rowOffset, 30);

	public static bool operator ==(TDWorldCamera left, TDWorldCamera right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDWorldCamera left, TDWorldCamera right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDWorldCamera? left, TDWorldCamera? right)
	{
		if (left.HasValue ^ right.HasValue)
		{
			if (!left.HasValue)
			{
				return right.Value.rowOffset == 0;
			}
			return left.Value.rowOffset == 0;
		}
		return left.GetValueOrDefault() == right.GetValueOrDefault();
	}

	public static bool operator !=(TDWorldCamera? left, TDWorldCamera? right)
	{
		return !(left == right);
	}
}
