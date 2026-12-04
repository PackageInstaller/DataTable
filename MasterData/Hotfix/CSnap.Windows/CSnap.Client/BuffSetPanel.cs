using System.Collections.Generic;
using CSnap.Core;
using CSnap.Gameplay;
using CustomGamePlay;
using Entitas;
using Model;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using cfg;
using cfg.common;

namespace CSnap.Client;

public class BuffSetPanel : LobbyBasePanelController
{
	private MonoBuffSetPanel monoData;

	private World currentWorld;

	public static TbPassiveSkillGroup _tbPassiveSkillGroup;

	private string _buffId;

	public static readonly List<int> SupermanList = new List<int> { 1, 2, 15, 16, 17, 36, 37, 41 };

	public static readonly List<int> KillSelfList = new List<int> { 50187001 };

	public Button gyroSetButton;

	private ModelGMBattle _modelGmBattle;

	protected override void OnOpen()
	{
		AddUpdate();
		_modelGmBattle = ModelFacade4Battle.GetModel<ModelGMBattle>();
		if (currentWorld == null)
		{
			currentWorld = MonoSingleton<UIViewManager>.Instance.GetWorld();
		}
		Tables tables = currentWorld.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables();
		if (_tbPassiveSkillGroup == null)
		{
			_tbPassiveSkillGroup = tables.TbPassiveSkillGroup;
		}
		ShowAllBuffPanel();
	}

	private void OpenGyro()
	{
		if (currentWorld.GetService<IInputService>(EServiceType.Input) is InputService_Mobile inputService_Mobile)
		{
			inputService_Mobile.SetGyroInputOpen(state: true);
		}
	}

	protected override void OnClose()
	{
		RemoveUpdate();
		_modelGmBattle = null;
	}

	protected override void OnUpdate()
	{
		if (currentWorld == null)
		{
			currentWorld = MonoSingleton<UIViewManager>.Instance.GetWorld();
		}
	}

	public void InputValueChanged(string str)
	{
		_buffId = str;
	}

	public void ShowAllBuffPanel()
	{
		monoData.listBuffItem.RemoveAll();
		if (PawnUtil.LocalRoleEntity(currentWorld) == null)
		{
			return;
		}
		foreach (int data in _modelGmBattle.buffList)
		{
			GameObject gameObject = monoData.listBuffItem.AddListItem();
			gameObject.transform.GetChild(0).GetComponent<TextMeshProUGUI>().SetText(IntToStringCache.ToStringCached(data));
			gameObject.transform.GetChild(1).GetComponent<Button>().onClick.AddListener(() =>
			{
				InGameGmPanelController.SendGMCommand(InGameGmPanelController.BuildCommandString(new Command
				{
					name = "GmRemovePassiveSkillGroup",
					paramList = new List<string> { data.ToString() }
				}));
				_modelGmBattle.buffList.Remove(data);
				ShowAllBuffPanel();
			});
		}
	}

	public void SetBuffId()
	{
		if (!string.IsNullOrEmpty(_buffId))
		{
			int.TryParse(_buffId, out var result);
			if (result != 0)
			{
				SetSingleBuffID(result);
			}
		}
	}

	private void OnClickSuperman()
	{
		foreach (int superman in SupermanList)
		{
			SetSingleBuffID(superman);
		}
	}

	private void OnClickKillSelf()
	{
		foreach (int killSelf in KillSelfList)
		{
			SetSingleBuffID(killSelf);
		}
	}

	private void OnClickRunFast()
	{
		SetSingleBuffID(20);
	}

	private void OnClickAttackResetCD()
	{
		SetSingleBuffID(57);
	}

	private void OnClickExtendedMagazine()
	{
		SetSingleBuffID(1001);
	}

	private void SetSingleBuffID(int buffID)
	{
		if (!_modelGmBattle.buffList.Contains(buffID))
		{
			_modelGmBattle.buffList.Add(buffID);
			Entity entity = PawnUtil.LocalRoleEntity(currentWorld);
			if (entity != null)
			{
				InGameGmPanelController.SendGMCommand(InGameGmPanelController.BuildCommandString(new Command
				{
					name = "GmAddPassiveSkillGroup",
					paramList = new List<string> { buffID.ToString() }
				}));
				ShowAllBuffPanel();
			}
		}
	}

	public void RemoveBuffID()
	{
		if (_buffId.Length > 0 && PawnUtil.LocalRoleEntity(currentWorld) != null)
		{
			if (int.TryParse(_buffId, out var result))
			{
				InGameGmPanelController.SendGMCommand(InGameGmPanelController.BuildCommandString(new Command
				{
					name = "GmRemovePassiveSkillGroup",
					paramList = new List<string> { result.ToString() }
				}));
			}
			ShowAllBuffPanel();
		}
	}

	public void ClearBuffId()
	{
		_buffId = "";
		monoData.inputBuffId.text = "";
		PawnUtil.LocalRoleEntity(currentWorld);
		foreach (int buff in _modelGmBattle.buffList)
		{
			InGameGmPanelController.SendGMCommand(InGameGmPanelController.BuildCommandString(new Command
			{
				name = "GmRemovePassiveSkillGroup",
				paramList = new List<string> { buff.ToString() }
			}));
		}
		_modelGmBattle.buffList.Clear();
		ShowAllBuffPanel();
	}

	private void ReturnParent()
	{
		CloseRequest(this);
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = gameObject.GetComponent<MonoBuffSetPanel>();
		}
	}

	protected override void AddListeners()
	{
		monoData.inputBuffId.onValueChanged.AddListener(InputValueChanged);
		monoData.btnSetBuffId.onClick.AddListener(SetBuffId);
		monoData.btnRemoveBuffID.onClick.AddListener(RemoveBuffID);
		monoData.btnClearBuffId.onClick.AddListener(ClearBuffId);
		monoData.btnSuperman.onClick.AddListener(OnClickSuperman);
		monoData.btnKillSelf.onClick.AddListener(OnClickKillSelf);
		monoData.btnRunFast.onClick.AddListener(OnClickRunFast);
		monoData.btnAttackResetCD.onClick.AddListener(OnClickAttackResetCD);
		monoData.btnExtendedMagazine.onClick.AddListener(OnClickExtendedMagazine);
	}

	protected override void RemoveListeners()
	{
		monoData.inputBuffId.onValueChanged.RemoveListener(InputValueChanged);
		monoData.btnSetBuffId.onClick.RemoveListener(SetBuffId);
		monoData.btnClearBuffId.onClick.RemoveListener(ClearBuffId);
		monoData.btnRemoveBuffID.onClick.RemoveListener(RemoveBuffID);
		monoData.btnSuperman.onClick.RemoveListener(OnClickSuperman);
		monoData.btnKillSelf.onClick.RemoveListener(OnClickKillSelf);
		monoData.btnRunFast.onClick.RemoveListener(OnClickRunFast);
		monoData.btnAttackResetCD.onClick.RemoveListener(OnClickAttackResetCD);
		monoData.btnExtendedMagazine.onClick.RemoveListener(OnClickExtendedMagazine);
	}
}
