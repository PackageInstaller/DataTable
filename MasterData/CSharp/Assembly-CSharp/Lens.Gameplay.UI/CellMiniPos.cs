using Azur.Gameplay.UI;
using Lens.Framework.Extension;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI.Map;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellMiniPos : UIModule
{
	private const string SELECT_TAB_ID = "selectTabId";

	public LTabGroupBinderWrapInt selectTabId;

	private const string ENEMY_DIR = "enemyDir";

	private const string PLAYER_DIR = "playerDir";

	private const string PLAYER = "player";

	private const string TRANS = "trans";

	private const string TEAMMATE_DIR = "teamMateDir";

	private RectTransform m_enemyDir;

	private RectTransform m_playerDir;

	private RectTransform m_player;

	private RectTransform m_trans;

	private RectTransform m_teamMateDir;

	private MapBuilderData m_mapData;

	private Transform m_entityTransform;

	private EntityHandle m_mainControl;

	private RelativeTransform m_redPlayerTransform;

	private static readonly Vector3 HIDDEN_POSITION = new Vector3(10000f, 10000f, 0f);

	public override void BindComponent()
	{
		base.BindComponent();
		m_enemyDir = bind.GetComponent<RectTransform>("enemyDir");
		m_playerDir = bind.GetComponent<RectTransform>("playerDir");
		m_player = bind.GetComponent<RectTransform>("player");
		m_trans = bind.GetComponent<RectTransform>("trans");
		m_teamMateDir = bind.GetComponent<RectTransform>("teamMateDir");
		selectTabId = new LTabGroupBinderWrapInt("selectTabId", bind);
	}

	public override void Created()
	{
	}

	public override void OnPreOpen()
	{
	}

	public override void OnClose()
	{
		m_mainControl = null;
		m_redPlayerTransform = null;
	}

	public void SetMapData(MapBuilderData mapData)
	{
		m_mapData = mapData;
	}

	public void SetEntityTransform(Transform entityTransform)
	{
		m_entityTransform = entityTransform;
	}

	public void Refresh()
	{
		if (bind != null)
		{
			switch (selectTabId.Value)
			{
			case 2:
				RefreshPlayerNodePos();
				break;
			case 3:
				RefreshEnemyNodePos();
				break;
			case 8:
				RefreshTeamMatePos();
				break;
			default:
				SetPos();
				break;
			}
		}
	}

	private void SetPos()
	{
		if (bind != null && !(m_trans == null) && !(m_entityTransform == null) && m_mapData != null)
		{
			Vector3 position = m_entityTransform.position;
			Vector2 vector = m_mapData.WorldToLocal(position);
			m_trans.SetAnchoredPosition(vector.x, vector.y);
		}
	}

	private void RefreshPlayerNodePos()
	{
		if (bind != null)
		{
			if (m_mainControl == null)
			{
				m_mainControl = AzurWorld.playerMgr.myPlayerData.GetPlayerMainControl();
			}
			if (m_mainControl == null || m_mainControl.entity == null)
			{
				SetTransActive(isActive: false);
				return;
			}
			SetTransActive(isActive: true);
			RelativeTransform transform = m_mainControl.entity.transform;
			Vector3 position = transform.position;
			Vector3 worldEulerAngles = transform.worldEulerAngles;
			Vector2 vector = m_mapData.WorldToLocal(position);
			m_trans.SetAnchoredPosition(vector.x, vector.y);
			float z = 0f - worldEulerAngles.y + m_mapData.zRot;
			m_playerDir.SetLocalEulerAngles(0f, 0f, z);
		}
	}

	private void RefreshEnemyNodePos()
	{
		if (bind != null)
		{
			if (m_redPlayerTransform == null)
			{
				m_redPlayerTransform = GetRedPlayerControllingEntity();
			}
			if (m_redPlayerTransform == null)
			{
				SetTransActive(isActive: false);
				return;
			}
			SetTransActive(isActive: true);
			Vector3 position = m_redPlayerTransform.position;
			Vector3 worldEulerAngles = m_redPlayerTransform.worldEulerAngles;
			Vector2 vector = m_mapData.WorldToLocal(position);
			m_trans.SetAnchoredPosition(vector.x, vector.y);
			float z = 0f - worldEulerAngles.y + m_mapData.zRot;
			m_enemyDir.SetLocalEulerAngles(0f, 0f, z);
		}
	}

	private void RefreshTeamMatePos()
	{
		if (bind != null)
		{
			SetTransActive(isActive: true);
			Vector3 position = m_entityTransform.position;
			Vector3 eulerAngles = m_entityTransform.rotation.eulerAngles;
			Vector2 vector = m_mapData.WorldToLocal(position);
			m_trans.SetAnchoredPosition(vector.x, vector.y);
			float z = 0f - eulerAngles.y + m_mapData.zRot;
			m_teamMateDir.SetLocalEulerAngles(0f, 0f, z);
		}
	}

	private void SetTransActive(bool isActive)
	{
		if (m_trans != null && !isActive)
		{
			m_trans.anchoredPosition = new Vector2(HIDDEN_POSITION.x, HIDDEN_POSITION.y);
		}
	}

	private RelativeTransform GetRedPlayerControllingEntity()
	{
		EntityHandle kiBoFieldEntity = BattleManager.kiBoFieldEntity;
		if (kiBoFieldEntity != null && kiBoFieldEntity.entity != null && kiBoFieldEntity.entity is KiBoFieldEntity { data: not null } kiBoFieldEntity2)
		{
			EntityHandle redPlayer = kiBoFieldEntity2.data.redPlayer;
			if (redPlayer != null && redPlayer.IsValid())
			{
				PlayerEntity entity = redPlayer.GetEntity<PlayerEntity>();
				if (entity != null && entity.data != null)
				{
					EntityHandle controllingEntity = entity.data.controllingEntity;
					if (controllingEntity != null && controllingEntity.IsValid())
					{
						return controllingEntity.entity.transform;
					}
				}
			}
		}
		return null;
	}
}
