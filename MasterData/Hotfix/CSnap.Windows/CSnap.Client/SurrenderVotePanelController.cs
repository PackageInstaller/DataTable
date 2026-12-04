using System.Collections.Generic;
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.UIFramework;
using CustomGamePlay;
using Entitas;
using UnityEngine;

namespace CSnap.Client;

public class SurrenderVotePanelController : APanelController
{
	private MonoSurrenderVotePanelController monoData;

	private UILayoutGroup _listPlayerLayout;

	private List<uint> _listVoteRecord;

	private List<uint> _listVoteResult;

	private int _agreeCount;

	private int _needVoteCount;

	private bool _bSelfVote;

	private uint _closeUITimer;

	private int _curJoinVotePlayerNum;

	protected override void OnInit()
	{
		_listPlayerLayout = monoData.listPlayer.GetComponent<UILayoutGroup>();
	}

	protected override void OnOpen()
	{
		UIUtils.SetActive(monoData.goVote, flag: false);
		UIUtils.SetActive(monoData.goVoted, flag: false);
		monoData.layoutMainBox.RefreshLayout();
		_listVoteRecord = CollectionPool<List<uint>, uint>.Get();
		_listVoteResult = CollectionPool<List<uint>, uint>.Get();
		AddUpdate();
	}

	protected override void OnClose()
	{
		if (_listVoteRecord != null)
		{
			CollectionPool<List<uint>, uint>.Release(_listVoteRecord);
			_listVoteRecord = null;
		}
		if (_listVoteResult != null)
		{
			CollectionPool<List<uint>, uint>.Release(_listVoteResult);
			_listVoteResult = null;
		}
		if (_agreeCount < _needVoteCount)
		{
			MonoSingleton<UIViewManager>.Instance.ShowBroadCast(1808);
		}
		if (_closeUITimer != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_closeUITimer);
			_closeUITimer = 0u;
		}
		RemoveUpdate();
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	private void Refresh()
	{
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		GameSurrenderComponent singletonComponent = world.GetSingletonComponent<GameSurrenderComponent>(createNew: false);
		Entity entity = PawnUtil.LocalPlayerEntity(world);
		uint? num = ((entity == null) ? ((uint?)null) : entity.GetComponent<PlayerPropertyAvartarComponent>()?.GroupId);
		uint num2 = (num.HasValue ? (num.Value - 1) : 0u);
		if (singletonComponent != null && num2 >= 0 && num2 < singletonComponent.TeamSurrenderStateList.Count)
		{
			EGameSurrenderState eGameSurrenderState = singletonComponent.TeamSurrenderStateList.get_Item((int)num2);
			if (eGameSurrenderState == EGameSurrenderState.SurrenderVoting || eGameSurrenderState == EGameSurrenderState.SurrenderGetRet)
			{
				bool flag = false;
				int i = 0;
				for (int count = singletonComponent.TeamSurrenderRecord.Count; i < count; i++)
				{
					if (i < _listVoteRecord.Count)
					{
						if (_listVoteRecord.get_Item(i) != singletonComponent.TeamSurrenderRecord.get_Item(i))
						{
							flag = true;
							break;
						}
						continue;
					}
					flag = true;
					break;
				}
				if (flag)
				{
					_bSelfVote = false;
					_agreeCount = 0;
					_listVoteRecord.Clear();
					_listVoteRecord.AddRange(singletonComponent.TeamSurrenderRecord);
					monoData.listPlayer.IdleAll();
					_curJoinVotePlayerNum = 0;
					int j = 0;
					for (int num3 = _listVoteRecord.Count / 2; j < num3; j++)
					{
						int num4 = j * 2;
						int num5 = j * 2 + 1;
						uint num6 = ((num4 < _listVoteRecord.Count) ? _listVoteRecord.get_Item(num4) : 0u);
						Entity entity2 = world.GetEntity(num6);
						if (((entity2 == null) ? ((uint?)null) : entity2.GetComponent<PlayerPropertyAvartarComponent>()?.GroupId) == num)
						{
							EGameSurrenderValueEnum eGameSurrenderValueEnum = EGameSurrenderValueEnum.None;
							if (num5 < _listVoteRecord.Count)
							{
								eGameSurrenderValueEnum = (EGameSurrenderValueEnum)_listVoteRecord.get_Item(num5);
							}
							if (eGameSurrenderValueEnum != EGameSurrenderValueEnum.None && _listVoteResult.IndexOf(num6) == -1)
							{
								_listVoteResult.Add(num6);
								_listVoteResult.Add((uint)eGameSurrenderValueEnum);
							}
							if (eGameSurrenderValueEnum == EGameSurrenderValueEnum.Agree)
							{
								_agreeCount++;
							}
							if (entity.ID == num6 && eGameSurrenderValueEnum != EGameSurrenderValueEnum.None)
							{
								_bSelfVote = true;
							}
							_curJoinVotePlayerNum++;
						}
					}
					for (int k = 0; k < _curJoinVotePlayerNum; k++)
					{
						int num7 = k * 2 + 1;
						SurrenderVoteItemView component = monoData.listPlayer.AddListItem().GetComponent<SurrenderVoteItemView>();
						EGameSurrenderValueEnum eGameSurrenderValueEnum2 = ((num7 < _listVoteResult.Count) ? ((EGameSurrenderValueEnum)_listVoteResult.get_Item(num7)) : EGameSurrenderValueEnum.None);
						if (component != null)
						{
							switch (eGameSurrenderValueEnum2)
							{
							case EGameSurrenderValueEnum.None:
								UIUtils.SetImageColor(component.imgVoteValue, "7a8b92");
								break;
							case EGameSurrenderValueEnum.Agree:
								UIUtils.SetImageColor(component.imgVoteValue, "40dbc9");
								break;
							case EGameSurrenderValueEnum.DisAgree:
								UIUtils.SetImageColor(component.imgVoteValue, "f96666");
								break;
							}
						}
					}
					_listPlayerLayout?.RefreshLayout();
				}
				if (_curJoinVotePlayerNum == 1 || _curJoinVotePlayerNum == 2)
				{
					_needVoteCount = _curJoinVotePlayerNum;
				}
				else
				{
					_needVoteCount = _curJoinVotePlayerNum - 1;
				}
				if (eGameSurrenderState == EGameSurrenderState.SurrenderVoting)
				{
					int num8 = (((int)num2 < singletonComponent.TeamSurrenderTimeList.Count) ? ((int)singletonComponent.TeamSurrenderTimeList.get_Item((int)num2)) : 0);
					BaseGameModeConfigData curModeConfigData = GameConfigManager.GetCurModeConfigData(world);
					num8 = Mathf.Max(0, (int)((float)(num8 + curModeConfigData.SurrenderVoteTime) - world.CommandFrameTime));
					if (_bSelfVote)
					{
						monoData.goVote.SetActive(value: false);
						monoData.goVoted.SetActive(value: true);
						monoData.txtVoting.SetText(18114uL, IntToStringCache.ToStringCached(num8));
					}
					else
					{
						monoData.goVote.SetActive(value: true);
						monoData.goVoted.SetActive(value: false);
						monoData.txtNeedVote.SetText(18118uL, IntToStringCache.ToStringCached(_agreeCount), IntToStringCache.ToStringCached(_needVoteCount));
						monoData.txtNo.SetText(18117uL, IntToStringCache.ToStringCached(num8));
					}
				}
				monoData.layoutMainBox.RefreshLayout();
			}
			else
			{
				StartCloseUI();
			}
		}
		else
		{
			CloseUI();
		}
	}

	protected override void OnUpdate()
	{
		Refresh();
	}

	private void StartCloseUI()
	{
		monoData.goVote.SetActive(value: false);
		monoData.goVoted.SetActive(value: true);
		if (_closeUITimer == 0)
		{
			World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
			world.GetSingletonComponent<GameSurrenderComponent>(createNew: false);
			Entity? entity = PawnUtil.LocalPlayerEntity(world);
			if (entity != null)
			{
				_ = entity.GetComponent<PlayerPropertyAvartarComponent>()?.GroupId;
			}
			monoData.txtVoting.SetText(18114uL, IntToStringCache.ToStringCached(0));
			monoData.listPlayer.IdleAll();
			_closeUITimer = MonoSingleton<TimerManager>.Instance.AddTimer(CloseUI, 1f);
		}
	}

	private void OnBtnYesClick()
	{
		_bSelfVote = true;
		MonoSingleton<UIViewManager>.Instance.SendSurrendMsg(EGameSurrenderValueEnum.Agree);
	}

	private void OnBtnNoClick()
	{
		_bSelfVote = true;
		MonoSingleton<UIViewManager>.Instance.SendSurrendMsg(EGameSurrenderValueEnum.DisAgree);
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoSurrenderVotePanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnYes.onClick.AddListener(OnBtnYesClick);
		monoData.btnNo.onClick.AddListener(OnBtnNoClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnYes.onClick.RemoveListener(OnBtnYesClick);
		monoData.btnNo.onClick.RemoveListener(OnBtnNoClick);
	}
}
