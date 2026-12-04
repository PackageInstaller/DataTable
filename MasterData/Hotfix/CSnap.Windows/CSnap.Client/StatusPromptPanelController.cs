using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using UnityEngine;

namespace CSnap.Client;

public class StatusPromptPanelController : APanelController
{
	private struct StatusPromptItem
	{
		private GameObject mObj;

		private float mTime;

		public StatusPromptItem(GameObject _obj, float _time, ulong _languageId)
		{
			mObj = _obj;
			mTime = _time;
			_obj.GetComponentInChildren<UITextMeshPro>().SetText(_languageId);
		}

		public GameObject Tick(float _dt)
		{
			mTime -= _dt;
			if (mTime > 0f)
			{
				return null;
			}
			OnTimeOut();
			return mObj;
		}

		private void OnTimeOut()
		{
			mObj.GetComponentInChildren<Animator>()?.Play("Ani_StatusPromptPanelController_Out");
		}
	}

	private MonoStatusPromptPanelController monoData;

	private List<StatusPromptItem> mCachedList;

	protected override void OnOpen()
	{
		base.OnOpen();
		Signals.Get<AddStatusPrompt>().AddListener(OnAddStatusPrompt);
		mCachedList = new List<StatusPromptItem>(20);
		AddUpdate();
	}

	protected override void OnClose()
	{
		Signals.Get<AddStatusPrompt>().RemoveListener(OnAddStatusPrompt);
		mCachedList.Clear();
		mCachedList = null;
		RemoveUpdate();
		base.OnClose();
	}

	private void OnAddStatusPrompt(ulong _languageId)
	{
		GameObject gameObject = monoData.listStatusPrompt.AddListItem();
		if (!(null == gameObject))
		{
			StatusPromptItem item = new StatusPromptItem(gameObject, 3f, _languageId);
			mCachedList.Add(item);
		}
	}

	protected override void OnUpdate()
	{
		base.OnUpdate();
		float deltaTime = Time.deltaTime;
		for (int num = mCachedList.Count - 1; num >= 0; num--)
		{
			StatusPromptItem value = mCachedList.get_Item(num);
			GameObject gameObject = value.Tick(deltaTime);
			if (null == gameObject)
			{
				mCachedList.set_Item(num, value);
			}
			else
			{
				monoData.listStatusPrompt.IdleItem(gameObject);
				mCachedList.RemoveAt(num);
			}
		}
		if (mCachedList.Count == 0)
		{
			MonoSingleton<UIViewManager>.Instance.CloseScreen("StatusPromptPanelController");
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoStatusPromptPanelController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
