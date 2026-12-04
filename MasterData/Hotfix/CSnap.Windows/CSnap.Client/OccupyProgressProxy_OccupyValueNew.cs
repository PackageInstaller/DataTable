#define LOG_PUBLISH
using CSnap.Core;
using CustomGamePlay;
using Entitas;
using UnityEngine;
using UnityEngine.UI;
using cfg.common;

namespace CSnap.Client;

public class OccupyProgressProxy_OccupyValueNew : IOccupyProgressProxy
{
	private OverheatBarPanelController mPanelController;

	private World mWorld;

	private uint mEntityId;

	private InteractOccupyComponent mOccupyCom;

	private ulong mLanguageId;

	private ulong mLastLanguageId;

	private Color OccupyColor_Team;

	private Color OccupyColor_Enemy;

	private Color OccupyColor_None;

	public bool OnOpen(OverheatBarPanelController _panelController, InteractOccupyUIParamData _openData)
	{
		mPanelController = _panelController;
		mWorld = MonoSingleton<UIViewManager>.Instance.GetWorld();
		mEntityId = _openData.InteractId;
		InitColorParams();
		return OnUpdate();
	}

	public void OnClose()
	{
		mLanguageId = 0uL;
		mLastLanguageId = 0uL;
		mPanelController = null;
		mOccupyCom = null;
	}

	private bool InitColorParams()
	{
		float num = 1f / 255f;
		GameConst gameConst = GameConfigManager.GetTables(mWorld).TbGameConst.Get(60012);
		if (gameConst == null)
		{
			Log.Error($"[Occupy]@Houki GameConst Not Define Team Color Of Id : 【{60012}】！！！");
			return false;
		}
		if (gameConst.IntArray.Count < 4)
		{
			Log.Error($"[Occupy]@Houki GameConst Team Color Number Smaller Than 4 Of Id : 【{60012}】！！！");
			return false;
		}
		OccupyColor_Team = new Color((float)gameConst.IntArray.get_Item(0) * num, (float)gameConst.IntArray.get_Item(1) * num, (float)gameConst.IntArray.get_Item(2) * num, (float)gameConst.IntArray.get_Item(3) * num);
		gameConst = GameConfigManager.GetTables(mWorld).TbGameConst.Get(60013);
		if (gameConst == null)
		{
			Log.Error($"[Occupy]@Houki GameConst Not Define Team Color Of Id : 【{60013}】！！！");
			return false;
		}
		if (gameConst.IntArray.Count < 4)
		{
			Log.Error($"[Occupy]@Houki GameConst Team Color Number Smaller Than 4 Of Id : 【{60013}】！！！");
			return false;
		}
		OccupyColor_Enemy = new Color((float)gameConst.IntArray.get_Item(0) * num, (float)gameConst.IntArray.get_Item(1) * num, (float)gameConst.IntArray.get_Item(2) * num, (float)gameConst.IntArray.get_Item(3) * num);
		OccupyColor_None = Color.white;
		return true;
	}

	public bool OnUpdate()
	{
		if (!TickOpenData())
		{
			return false;
		}
		CalcFillValue();
		CalcLanguageId();
		return true;
	}

	private bool TickOpenData()
	{
		if (mWorld == null)
		{
			return false;
		}
		Entity entity = PawnUtil.LocalRoleEntity(mWorld);
		if (entity == null)
		{
			return false;
		}
		Entity entity2 = mWorld.GetEntity(mEntityId);
		if (entity2 == null)
		{
			return false;
		}
		BoundaryListenerComponent component = entity2.GetComponent<BoundaryListenerComponent, Game>();
		if (component == null)
		{
			return false;
		}
		if (!component.CheckInBoundary(entity))
		{
			return false;
		}
		mOccupyCom = entity2.GetComponent<InteractOccupyComponent, Game>();
		if (mOccupyCom == null)
		{
			return false;
		}
		return true;
	}

	private void CalcFillValue()
	{
		Entity entity = PawnUtil.LocalRoleEntity(mWorld);
		if (entity != null)
		{
			int teamGroupId = (int)TeamUtils.GetTeamGroupId(mWorld, entity);
			Image imgOccupyBarForward = mPanelController.MonoData.imgOccupyBarForward;
			Image imgOccupyBarBack = mPanelController.MonoData.imgOccupyBarBack;
			if (-1 == mOccupyCom.RemainTeamId)
			{
				imgOccupyBarForward.color = GetTeamColor(teamGroupId, mOccupyCom.OccupiedTeamId);
				imgOccupyBarBack.color = GetTeamColor(teamGroupId, mOccupyCom.OccupiedTeamId);
				imgOccupyBarForward.fillAmount = 1f;
			}
			else
			{
				imgOccupyBarForward.fillAmount = 1f - mOccupyCom.RuntimeValue / (float)mOccupyCom.GetConfigMaxCount();
				imgOccupyBarForward.color = OccupyColor_None;
				imgOccupyBarBack.color = GetTeamColor(teamGroupId, mOccupyCom.RemainTeamId);
			}
		}
	}

	private void CalcLanguageId()
	{
		Entity entity = mWorld.GetEntity(mEntityId);
		if (entity == null)
		{
			return;
		}
		Entity entity2 = PawnUtil.LocalRoleEntity(mWorld);
		if (entity2 == null)
		{
			return;
		}
		int teamGroupId = (int)TeamUtils.GetTeamGroupId(mWorld, entity2);
		if (-2 == mOccupyCom.CurOccupyingTeam)
		{
			mLanguageId = 18008uL;
		}
		else if (-1 == mOccupyCom.CurOccupyingTeam)
		{
			mLanguageId = 0uL;
		}
		else if (teamGroupId == mOccupyCom.CurOccupyingTeam)
		{
			mLanguageId = (ulong)((mOccupyCom.RemainValue == mOccupyCom.GetConfigMaxCount()) ? 0 : 18006);
		}
		else
		{
			mLanguageId = (ulong)((mOccupyCom.RemainValue == mOccupyCom.GetConfigMaxCount()) ? 0 : 18007);
		}
		if (mLanguageId == 0L)
		{
			UIUtils.SetActive(mPanelController.MonoData.txtOccupyProgress.gameObject, flag: false);
			return;
		}
		UIUtils.SetActive(mPanelController.MonoData.txtOccupyProgress.gameObject, flag: true);
		if (mLanguageId != mLastLanguageId)
		{
			mLastLanguageId = mLanguageId;
			mPanelController.MonoData.txtOccupyProgress.SetText(mLanguageId);
		}
	}

	private Color GetTeamColor(int _localTeamId, int _checkTeamId)
	{
		if (_checkTeamId < 0)
		{
			return OccupyColor_None;
		}
		if (_localTeamId == _checkTeamId)
		{
			return OccupyColor_Team;
		}
		return OccupyColor_Enemy;
	}
}
