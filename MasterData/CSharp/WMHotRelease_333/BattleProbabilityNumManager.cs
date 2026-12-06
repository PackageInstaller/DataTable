using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class BattleProbabilityNumManager : IUndo
{
	private const int stackCountLimit = 10;

	private List<int> _seedList = new List<int>();

	private Stack<float> _pnStack = new Stack<float>();

	private List<Dictionary<string, object>> _records = new List<Dictionary<string, object>>();

	public static BattleProbabilityNumManager Inst
	{
		[CompilerGenerated]
		get
		{
			return BaseBattleScene.inst.probabilityNumManager;
		}
	}

	public BattleProbabilityNumManager()
	{
		UndoCtrl.inst.Add(this, UndoPriority.High);
		_pnStack = new Stack<float>(10);
		CreateNewStack();
	}

	private void CreateNewStack()
	{
		int num = (int)((!BaseBattleScene.inst.FromVideo) ? DateTime.Now.Ticks : BattleVideoManager.Inst.Player.GetRandomSeed());
		_seedList.Add(num);
		BattleVideoManager.Inst.Recorder.RecordRandomSeed(num);
		UnityEngine.Random.InitState(num);
		for (int i = 0; i < 10; i++)
		{
			_pnStack.Push(UnityEngine.Random.Range(0f, 1f));
		}
	}

	public float GetNum()
	{
		if (_pnStack.Count == 0)
		{
			CreateNewStack();
		}
		return _pnStack.Pop();
	}

	public void RevertStack(float randomNum)
	{
		_pnStack.Push(randomNum);
	}

	public void OnDestroy()
	{
		_pnStack.Clear();
		_seedList.Clear();
	}

	public void Undo(PerformData performData)
	{
		Dictionary<string, object> dictionary = _records.Undo();
		if (dictionary != null)
		{
			List<int> collection = dictionary.get_Item("list") as List<int>;
			_seedList.Clear();
			_seedList = new List<int>(collection);
			Stack<float> collection2 = dictionary.get_Item("stack") as Stack<float>;
			_pnStack.Clear();
			_pnStack = new Stack<float>(collection2);
		}
	}

	public void Record()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("list", new List<int>(_seedList));
		dictionary.Add("stack", new Stack<float>(_pnStack));
		Dictionary<string, object> data = dictionary;
		_records.Record(data);
	}
}
