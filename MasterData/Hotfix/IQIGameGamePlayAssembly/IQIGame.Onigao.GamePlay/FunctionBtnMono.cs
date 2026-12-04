using CfgTable;
using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

[RequireComponent(typeof(ExButton))]
public class FunctionBtnMono : MonoBehaviour
{
	[Header("功能ID")]
	[SerializeField]
	private int FunctionCid;

	[Header("功能 未开启/开启 显示的节点")]
	[SerializeField]
	private GameObject Lock;

	[SerializeField]
	private GameObject Unlock;

	private bool _externalActive = true;

	private bool _hasStateNodes;

	private void Awake()
	{
		_hasStateNodes = Lock != null && Unlock != null;
		MsgDispatcher.AddListener<int>(MsgEventType.FunctionOpen, CheckOpen);
		MsgDispatcher.AddListener(MsgEventType.FunctionStateRefresh, RefreshFunctionState);
		GetComponent<ExButton>().funcCheckIsCanClick = ClickFunctionBtn;
		RefreshBtnActive();
	}

	private bool ClickFunctionBtn(ExButton button)
	{
		if (FunctionCid <= 0)
		{
			return true;
		}
		CfgFunctionType cfgFunctionType = TableCenter.functionType.Get(FunctionCid);
		if (cfgFunctionType == null)
		{
			return true;
		}
		if (Singleton<FunctionModule>.Instance.CheckIsOpen(FunctionCid))
		{
			return true;
		}
		NoticeModule.ShowNoticeNoCall(NoticeConstant.ID_CommonFloat, cfgFunctionType.LockNotice);
		return false;
	}

	private void OnDestroy()
	{
		MsgDispatcher.RemoveListener<int>(MsgEventType.FunctionOpen, CheckOpen);
		MsgDispatcher.RemoveListener(MsgEventType.FunctionStateRefresh, RefreshFunctionState);
	}

	public void SetActive(bool active)
	{
		_externalActive = active;
		RefreshBtnActive();
	}

	private void CheckOpen(int functionCid)
	{
		if (FunctionCid == functionCid)
		{
			RefreshBtnActive();
		}
		else if (FunctionCid > 0)
		{
			CfgFunctionType cfgFunctionType = TableCenter.functionType.Get(FunctionCid);
			if (cfgFunctionType != null && cfgFunctionType.PreFunctionType == functionCid)
			{
				RefreshBtnActive();
			}
		}
	}

	private void RefreshFunctionState()
	{
		RefreshBtnActive();
	}

	private void RefreshBtnActive()
	{
		bool flag = Singleton<FunctionModule>.Instance.CheckIsOpen(FunctionCid);
		if (_hasStateNodes)
		{
			Lock.SetActive(!flag);
			Unlock.SetActive(flag);
			gameObject.SetActive(_externalActive);
		}
		else
		{
			gameObject.SetActive(_externalActive & flag);
		}
	}
}
