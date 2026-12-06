using Framework.Helper;
using Framework.Signal;
using GameLogic.Controller;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using GameLogic.Model;
using UnityEngine;

namespace GameLogic.UI;

public class UI_CustomKey : UIBase
{
	public GameObject uiObj_option;

	public UIComponent_CustomKey[] arrComponent_customKey = new UIComponent_CustomKey[7];

	public UI2DSprite[] arr_spriteSelectL = new UI2DSprite[2];

	public UI2DSprite[] arr_spriteSelectR = new UI2DSprite[2];

	public Transform uiTrans_bl;

	public Transform uiTrans_br;

	private Ctrl_CustomKey _ctrl;

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_CustomKey_RefreshPos>(CallBack_SetKeyPos);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_CustomKey_RefreshHandMode>(CallBack_SetHandMode);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_CustomKey_RefreshMove>(CallBack_MoveKeyPos);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_CustomKey_ShowOption>(CallBack_ShowOption);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_CustomKey_CheckOverlap>(CallBack_CheckOverlap);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_CustomKey_CheckOverlapAll>(CallBack_CheckOverlapAll);
		_ctrl = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_CustomKey>();
		GLMisc.SetActive(uiObj_option, in_enable: true);
		for (int i = 0; i < arrComponent_customKey.Length; i++)
		{
			arrComponent_customKey[i].Init(i, KeyState.Normal);
		}
	}

	public override void RequestData()
	{
		base.RequestData();
		_ctrl.RP_RequestData();
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_CustomKey_RefreshPos>(CallBack_SetKeyPos);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_CustomKey_RefreshHandMode>(CallBack_SetHandMode);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_CustomKey_RefreshMove>(CallBack_MoveKeyPos);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_CustomKey_ShowOption>(CallBack_ShowOption);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_CustomKey_CheckOverlap>(CallBack_CheckOverlap);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_CustomKey_CheckOverlapAll>(CallBack_CheckOverlapAll);
	}

	public void CB_LeftHand()
	{
		_ctrl.RP_SetHandMode(HandMode.Left);
	}

	public void CB_RightHand()
	{
		_ctrl.RP_SetHandMode(HandMode.Right);
	}

	public void CB_Reset()
	{
		_ctrl.RP_Reset();
	}

	public void CB_Quit()
	{
		closeMe();
	}

	public void CB_Save()
	{
		for (int i = 0; i < arrComponent_customKey.Length; i++)
		{
			arrComponent_customKey[i].SaveCoor();
		}
		_ctrl.RP_Save();
	}

	private void CallBack_SetKeyPos(int hand, Vector2[] pos)
	{
		if (hand == 0)
		{
			for (int i = 0; i < arrComponent_customKey.Length; i++)
			{
				if (arrComponent_customKey[i].key == KeyPosType.Skill || arrComponent_customKey[i].key == KeyPosType.Ougi)
				{
					arrComponent_customKey[i].transform.parent = uiTrans_bl;
				}
			}
		}
		else
		{
			for (int j = 0; j < arrComponent_customKey.Length; j++)
			{
				if (arrComponent_customKey[j].key == KeyPosType.Skill || arrComponent_customKey[j].key == KeyPosType.Ougi)
				{
					arrComponent_customKey[j].transform.parent = uiTrans_br;
				}
			}
		}
		for (int k = 0; k < arrComponent_customKey.Length; k++)
		{
			int key = (int)arrComponent_customKey[k].key;
			Transform transform = arrComponent_customKey[k].gameObject.transform;
			if (key < pos.Length)
			{
				transform.localPosition = pos[key];
			}
			else
			{
				transform.localPosition = Vector3.zero;
			}
		}
	}

	private void CallBack_SetHandMode(int hand)
	{
		if (hand == 0)
		{
			for (int i = 0; i < arr_spriteSelectL.Length; i++)
			{
				arr_spriteSelectL[i].color = CommonColor.C_FF8560;
			}
			for (int j = 0; j < arr_spriteSelectR.Length; j++)
			{
				arr_spriteSelectR[j].color = CommonColor.C_FFFFFF;
			}
		}
		else
		{
			for (int k = 0; k < arr_spriteSelectL.Length; k++)
			{
				arr_spriteSelectL[k].color = CommonColor.C_FFFFFF;
			}
			for (int l = 0; l < arr_spriteSelectR.Length; l++)
			{
				arr_spriteSelectR[l].color = CommonColor.C_FF8560;
			}
		}
		for (int m = 0; m < arrComponent_customKey.Length; m++)
		{
			arrComponent_customKey[m].SetHandMode(hand);
		}
	}

	private void CallBack_MoveKeyPos(int current, in Vector2 delta, in Rect border)
	{
		if (current >= 0 && current < arrComponent_customKey.Length)
		{
			arrComponent_customKey[current].SetMove(in delta, in border);
		}
	}

	private void CallBack_ShowOption(bool enabled)
	{
		if (enabled)
		{
			TweenAlpha.Begin(uiObj_option, 0.2f, 1f);
		}
		else
		{
			TweenAlpha.Begin(uiObj_option, 0.2f, 0.5f);
		}
	}

	private void CallBack_CheckOverlap(int current)
	{
		if (current < 0 || current >= arrComponent_customKey.Length)
		{
			return;
		}
		for (int i = 0; i < arrComponent_customKey.Length; i++)
		{
			if (i != current)
			{
				if (arrComponent_customKey[current].InArea(arrComponent_customKey[i].CheckPoint) || arrComponent_customKey[i].InArea(arrComponent_customKey[current].CheckPoint))
				{
					arrComponent_customKey[i].SetState(current, KeyState.Overlap);
					arrComponent_customKey[current].SetState(i, KeyState.Overlap);
				}
				else
				{
					arrComponent_customKey[i].SetState(current, KeyState.Normal);
					arrComponent_customKey[current].SetState(i, KeyState.Select);
				}
			}
		}
	}

	private void CallBack_CheckOverlapAll(int current)
	{
		bool overlap = false;
		for (int i = 0; i < arrComponent_customKey.Length; i++)
		{
			for (int j = i + 1; j < arrComponent_customKey.Length; j++)
			{
				if (arrComponent_customKey[i].InArea(arrComponent_customKey[j].CheckPoint) || arrComponent_customKey[j].InArea(arrComponent_customKey[i].CheckPoint))
				{
					arrComponent_customKey[i].SetState(j, KeyState.Overlap);
					arrComponent_customKey[j].SetState(i, KeyState.Overlap);
					overlap = true;
				}
				else
				{
					arrComponent_customKey[i].SetState(j, (i == current) ? KeyState.Select : KeyState.Normal);
					arrComponent_customKey[j].SetState(i, (j == current) ? KeyState.Select : KeyState.Normal);
				}
			}
		}
		_ctrl.RP_SetFinalState(overlap);
	}
}
