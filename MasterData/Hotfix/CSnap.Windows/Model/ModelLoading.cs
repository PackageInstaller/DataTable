using System.Collections.Generic;
using CSnap.Client;
using CSnap.Core;
using Main.Client;

namespace Model;

public class ModelLoading : ModelBase
{
	private Dictionary<int, int> _latestWindowTips;

	private Dictionary<int, TipListData> _tipListDataDic;

	protected override void Ctor()
	{
		base.Ctor();
		_latestWindowTips = CollectionPool<Dictionary<int, int>, KeyValuePair<int, int>>.Get();
		_tipListDataDic = CollectionPool<Dictionary<int, TipListData>, KeyValuePair<int, TipListData>>.Get();
		Signals.Get<PlayerQuitGameStateSignal>().AddListener(ExitGame);
	}

	protected override void Dtor()
	{
		base.Dtor();
		CollectionPool<Dictionary<int, int>, KeyValuePair<int, int>>.Release(_latestWindowTips);
		CollectionPool<Dictionary<int, TipListData>, KeyValuePair<int, TipListData>>.Release(_tipListDataDic);
		Signals.Get<PlayerQuitGameStateSignal>().RemoveListener(ExitGame);
	}

	protected override void OnReset()
	{
		_latestWindowTips.Clear();
		_tipListDataDic.Clear();
	}

	public void CreateTipListData(int refreshTypeId)
	{
		bool flag = _latestWindowTips.ContainsKey(refreshTypeId);
		TipListData tipListData = new TipListData(refreshTypeId, flag ? _latestWindowTips.get_Item(refreshTypeId) : (-1));
		_latestWindowTips.set_Item(refreshTypeId, tipListData.GetCurTipId());
		if (_tipListDataDic.ContainsKey(refreshTypeId))
		{
			_tipListDataDic.set_Item(refreshTypeId, tipListData);
		}
		else
		{
			_tipListDataDic.Add(refreshTypeId, tipListData);
		}
	}

	public void ClearTipListData(int refreshTypeId)
	{
		if (_tipListDataDic.ContainsKey(refreshTypeId))
		{
			_tipListDataDic.get_Item(refreshTypeId).Dispose();
			_tipListDataDic.Remove(refreshTypeId);
		}
	}

	public void ChangeTipByClick(int refreshTypeId)
	{
		if (_tipListDataDic.ContainsKey(refreshTypeId))
		{
			_tipListDataDic.get_Item(refreshTypeId).OnClick();
		}
	}

	public void ExitGame()
	{
		Main.Client.MonoSingleton<GameStateMgr>.Instance.SetGameState<GameState_ExitGameLoading>();
	}
}
