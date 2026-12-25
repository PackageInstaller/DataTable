using BlackJack.ConfigData;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class YunShanBigMapAreaPointParam : MonoBehaviour
{
	public enum MoveType
	{
		None,
		Run,
		Ship,
		LuoTuo
	}

	public int AreaId;

	public MoveType UnlockMoveType;

	private void Awake()
	{
		if (ConfigDataLoader.Instance.GetConfigDataYunShanAreaInfo(AreaId) == null)
		{
			Debug.LogErrorFormat("YunShanBigMapAreaPointParam AreaConfig is null Name:{0} AreaId:{1}", transform.name, AreaId);
		}
	}
}
