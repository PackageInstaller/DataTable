using System;
using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using Lean.Touch;

namespace IQIGame.Onigao.GamePlay;

public class PuzzleAdvParts : IReusableClass
{
	public int cid;

	protected PuzzleAdvContext context;

	protected UIPuzzleAdvManual manualUI;

	private bool _initialized;

	private bool _opened;

	private int _activeOperations;

	protected PuzzlePartsBehaviorController behavior => Singleton<PuzzleAdvModule>.Instance.curPartBehavior.GetParts(cid);

	protected bool isOpened
	{
		get
		{
			if (_opened)
			{
				return isActive;
			}
			return false;
		}
	}

	protected bool isActive
	{
		get
		{
			if (_initialized && context != null)
			{
				return context.isActive;
			}
			return false;
		}
	}

	public bool isBusy => _activeOperations != 0;

	public uint MaxStore => 5u;

	public bool BelongsTo(PuzzleAdvContext value)
	{
		if (isActive)
		{
			return context == value;
		}
		return false;
	}

	public void Initialize(PuzzleAdvContext context, int cid)
	{
		this.context = context;
		this.cid = cid;
		_initialized = true;
		OnInitialized();
	}

	protected virtual void OnInitialized()
	{
	}

	public async UniTask Open()
	{
		if (!isActive)
		{
			return;
		}
		BeginOperation();
		try
		{
			_opened = false;
			CfgPuzzleAdvParts cfgPuzzleAdvParts = TableCenter.puzzleAdvParts.Get(cid);
			bool bHaveManual = !string.IsNullOrEmpty(cfgPuzzleAdvParts.Prefab);
			if (bHaveManual)
			{
				string puzzleAdvPrefabPath = PathConstant.GetPuzzleAdvPrefabPath(cfgPuzzleAdvParts.Prefab);
				UIPuzzleAdvManual uIPuzzleAdvManual = await Singleton<PuzzleAdvModule>.Instance.ShowManual(puzzleAdvPrefabPath, cid, this);
				ThrowIfExpired();
				manualUI = uIPuzzleAdvManual;
			}
			_opened = true;
			bool flag = OnOpenParts();
			if (bHaveManual && isActive && manualUI != null)
			{
				manualUI.ShowContent();
			}
			if (flag && !bHaveManual && isActive)
			{
				Close();
			}
		}
		finally
		{
			EndOperation();
		}
	}

	protected virtual bool OnOpenParts()
	{
		return false;
	}

	public void Close()
	{
		Singleton<PuzzleAdvModule>.Instance.EnqueueClose(this);
	}

	public async UniTask ExecuteClose()
	{
		BeginOperation();
		try
		{
			ThrowIfExpired();
			bool num = _opened && Check();
			if (num)
			{
				_opened = false;
			}
			Release();
			Singleton<PuzzleAdvModule>.Instance.ReleasePartsDisplay(this);
			if (num)
			{
				await Singleton<PuzzleAdvModule>.Instance.GetBlurRT();
				CfgPuzzleAdvParts rConfig = TableCenter.puzzleAdvParts.Get(cid);
				bool bGotClue = false;
				if (rConfig.GetClue.Count > 0)
				{
					bGotClue = await Singleton<PuzzleAdvModule>.Instance.GotClue(rConfig.GetClue);
					ThrowIfExpired();
				}
				if (rConfig.DelClue > 0)
				{
					Singleton<PuzzleAdvModule>.Instance.RemoveClue(rConfig.DelClue);
				}
				if (rConfig.Story > 0)
				{
					await Singleton<StoryManager>.Instance.StartPlayStoryById(rConfig.Story);
					ThrowIfExpired();
				}
				context.SetPartsComplete(cid);
				ThrowIfExpired();
				Singleton<PuzzleAdvModule>.Instance.OnPartsCompleted(rConfig.NextRoom, bGotClue ? rConfig.NextParts : 0);
			}
		}
		finally
		{
			EndOperation();
		}
	}

	protected virtual bool Check()
	{
		return false;
	}

	public virtual void Release()
	{
		manualUI?.RegisterPartClicked(null);
		manualUI = null;
	}

	public virtual void PrepareRecycle()
	{
		_initialized = false;
		Release();
	}

	protected void BeginOperation()
	{
		_activeOperations++;
	}

	protected void EndOperation()
	{
		_activeOperations--;
	}

	protected void ThrowIfExpired()
	{
		if (!isActive)
		{
			throw new OperationCanceledException();
		}
	}

	public virtual void OnUpdate(float deltaTime, float unscaledDeltaTime)
	{
	}

	public virtual void OnFingerTap(LeanFinger finger)
	{
	}

	public virtual void OnGesture(List<LeanFinger> fingers)
	{
	}

	public virtual void OnReset()
	{
		cid = 0;
		context = null;
		manualUI = null;
		_initialized = false;
		_opened = false;
		_activeOperations = 0;
	}
}
