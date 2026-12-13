using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class DamageUIController : UIControllerBase
{
	private Camera m_canvasCamera;

	private SceneActorBase m_battleSceneActor;

	private bool m_cameraTopViewFlag;

	private Grid2D m_grid = Grid2D.Null;

	private int m_defaultFontSize;

	private List<float> m_fontMultiples;

	private List<int> m_damageSteps;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_mainUIState;

	[AutoBind("./State", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_textState;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_text;

	[AutoBind("./Text/Text1", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_text1;

	[AutoBind("./TiaoZiBattlePanel", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_expUIState;

	[AutoBind("./TiaoZiBattlePanel/JiSha/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_expText;

	public int ActorId
	{
		get
		{
			if (m_battleSceneActor == null)
			{
				return 0;
			}
			return m_battleSceneActor.ActorId;
		}
	}

	public Grid2D Grid => m_grid;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_defaultFontSize = m_text.fontSize;
	}

	public override void Clear()
	{
		base.Clear();
		m_battleSceneActor = null;
		m_grid = Grid2D.Null;
		m_damageSteps = null;
	}

	public void ShowDamage(ActorDamageParam _1, SceneActorBase _1, bool _1)
	{
		m_cameraTopViewFlag = _1;
		m_canvasCamera = gameObject.GetComponentInParent<Camera>();
		m_battleSceneActor = _1;
		m_grid = _1.m_grid;
		if (_1.m_damageType == ActorDamageParam.DamageType.Default && Grid2D._0024afb(m_grid, Grid2D.Null))
		{
			m_battleSceneActor = null;
		}
		if (!UpdateDamageTextPos())
		{
			gameObject.SetActiveSafely(_1: false);
			return;
		}
		switch (_1.m_damageType)
		{
		case ActorDamageParam.DamageType.Default:
			ShowDamageDefault(_1);
			break;
		case ActorDamageParam.DamageType.Exp:
			ShowExpValue(_1);
			break;
		}
	}

	private void ShowDamageDefault(ActorDamageParam _1)
	{
		string text = (_1.m_isDamage ? "-" : "+") + Mathf.Abs(_1.m_value);
		m_text.text = text;
		m_text1.SetTextSafely(text);
		m_text.fontSize = m_defaultFontSize;
		if (!_1.m_isDamage)
		{
			if (_1.m_shieldRestore)
			{
				m_mainUIState.SetToUIStateExtra("Shield");
			}
			else
			{
				m_mainUIState.SetToUIStateExtra("Heal");
			}
			return;
		}
		string textStateName = GetTextStateName(_1);
		if (textStateName != string.Empty)
		{
			m_textState.SetToUIStateExtra(textStateName);
		}
		else if (_1.m_isCritical)
		{
			m_mainUIState.SetToUIStateExtra("Critical");
		}
		else if (_1.m_restraint > 0)
		{
			m_mainUIState.SetToUIStateExtra("Broken");
		}
		else if (_1.m_restraint < 0)
		{
			m_mainUIState.SetToUIStateExtra("Restrained");
		}
		else if (_1.m_isDodge)
		{
			m_mainUIState.SetToUIStateExtra("Dodge");
		}
		else
		{
			m_mainUIState.SetToUIStateExtra("Normal");
		}
	}

	private void ShowExpValue(ActorDamageParam _1)
	{
		m_expUIState.SetToUIStateExtra("ShowJiSha");
		m_expText.SetTextSafely(_1.m_value);
	}

	private string GetTextStateName(ActorDamageParam _1)
	{
		if (BattleStaticVar.battleType != BattleType.BattleType_CTriditionalStyle)
		{
			return string.Empty;
		}
		if (m_damageSteps == null)
		{
			string[] array = ConfigDataUtils._0024LGb(ConfigableConstId.ConfigableConstId_DamageHurtValue).Split('|');
			m_damageSteps = new List<int>();
			string[] array2 = array;
			foreach (string s in array2)
			{
				m_damageSteps.Add(int.Parse(s));
			}
		}
		if (m_fontMultiples == null)
		{
			m_fontMultiples = new List<float>(4) { 1.1f, 1.3f, 1.5f, 1.7f, 2f };
		}
		string arg = string.Empty;
		if (_1.m_isCritical)
		{
			arg = "Crit";
		}
		else if (_1.m_restraint > 0)
		{
			arg = "Attri";
		}
		int count = m_damageSteps.Count;
		int num = Math.Abs(_1.m_value);
		int j;
		for (j = 0; j < count && j < 4 && num >= m_damageSteps.get_Item(j); j++)
		{
		}
		int fontSize = (int)((float)m_defaultFontSize * m_fontMultiples.get_Item(j));
		m_text.fontSize = fontSize;
		m_text1.fontSize = fontSize;
		string result = $"{j + 1}{arg}";
		if (_1.m_restraint < 0)
		{
			result = "Broken";
		}
		return result;
	}

	private bool UpdateDamageTextPos()
	{
		if (m_canvasCamera == null || (m_battleSceneActor == null && Grid2D._0024ZEb(m_grid, Grid2D.Null)))
		{
			return false;
		}
		Vector3 vector = Vector3.zero;
		if (m_battleSceneActor != null)
		{
			vector = m_battleSceneActor.HudRoot.position;
			if (m_cameraTopViewFlag && m_battleSceneActor.CharacterInfo != null)
			{
				vector = new Vector3(vector.x, 0f, vector.z + (m_battleSceneActor.CharacterInfo.IsGiantism ? (-1f) : (-0.3f)));
			}
		}
		else if (Grid2D._0024afb(m_grid, Grid2D.Null))
		{
			vector = Singleton<BattleSceneManager>.Instance.BattleMapInfo.GetPosFollowGrid2D(m_grid);
		}
		Camera mainCamera = MonoSingleton<BattleSceneCameraManager>.Instance.MainCamera;
		if (mainCamera == null)
		{
			return false;
		}
		Vector3 position = mainCamera.WorldToViewportPoint(vector + new Vector3(0f, 0.5f, 0f));
		Canvas componentInParent = GetComponentInParent<Canvas>();
		if (componentInParent == null)
		{
			return false;
		}
		position.z = componentInParent.GetComponent<RectTransform>().anchoredPosition3D.z;
		transform.position = m_canvasCamera.ViewportToWorldPoint(position);
		return true;
	}

	protected void LateUpdate()
	{
		UpdateDamageTextPos();
	}
}
