using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class BuffView
{
	public int guid;

	public int maker;

	public int buffID;

	public int stack;

	public int duration;

	public int startTime;

	public string effectName;

	public uint effectGuid;

	public int effectType;

	public int effectDynamicParam;

	public Quaternion effectRotation = Quaternion.identity;

	public string effectNormalName;

	public string effectPreviewName;

	public bool effectPreviewEnabled;

	public bool effectPreviewActive;

	public EBuffViewState state;

	private int _spBuff = -1;

	public bool visible => state != EBuffViewState.PreviewRemove;

	public bool isSpBuff
	{
		get
		{
			if (_spBuff == -1)
			{
				_spBuff = TableCenter.buff.Get(buffID).SpBuff;
			}
			return _spBuff == 1;
		}
	}

	public int timeLast => duration - (Singleton<BattleManager>.Instance.ctrl.data.realRound - startTime);
}
