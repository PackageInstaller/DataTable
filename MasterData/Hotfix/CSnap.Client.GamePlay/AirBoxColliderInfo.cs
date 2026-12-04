using CSnap.Core;
using CustomGamePlay;
using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class AirBoxColliderInfo : MonoBehaviour
{
	private BoxCollider mBoxCollider;

	private AirWallEffectController mEffectController;

	[Header("组ID,用于Flow控制开关,由父节点名称自动解析")]
	public int GroupID;

	[Header("ColliderID,由Cube排序自动解析")]
	public int SubIndex;

	[Header("归属队伍ID，-1不指定队伍")]
	public int TeamId = -1;

	[Header("是否显示特效")]
	public bool ShowEffect = true;

	[Header("动态还是静态开关,由FixAirBoxs和DynamicAirBoxs自动解析")]
	public bool IsFixed;

	[Header("对本队伍玩家阻挡类型")]
	public AirBoxBlockType PlayerBlockType = AirBoxBlockType.OnlyEnter;

	[Header("对怪物阻挡类型")]
	public AirBoxBlockType MonsterBlockType = AirBoxBlockType.OnlyEnter;

	[Header("对友方队伍阻挡类型")]
	[HideInInspector]
	public AirBoxBlockType FirendTeamBlockType = AirBoxBlockType.OnlyEnter;

	[Header("对敌方队伍阻挡类型")]
	public AirBoxBlockType EnemyTeamBlockType = AirBoxBlockType.OnlyEnter;

	[HideInInspector]
	public bool IsCheckBox;

	public Vector3 DirCenterPos;

	private Vector2 m_TillingScale;

	private Vector2 m_TillingOffset;

	private Collider m_Collider;

	private AirBoxSingleConfig mAirBoxSingleConfig;

	public void Init(Transform _parent, AirBoxSingleConfig _airBoxSingleConfig)
	{
		ClearData();
		InitConfigData(_airBoxSingleConfig);
		InitTrans(_parent);
		InitEffectController();
	}

	private void InitConfigData(AirBoxSingleConfig _airBoxSingleConfig)
	{
		mAirBoxSingleConfig = _airBoxSingleConfig;
		GroupID = _airBoxSingleConfig.groupID;
		SubIndex = _airBoxSingleConfig.subIndex;
		TeamId = _airBoxSingleConfig.TeamId;
		m_TillingScale = _airBoxSingleConfig.TillingScale.ToVector2();
		m_TillingOffset = _airBoxSingleConfig.TillingOffset.ToVector2();
		IsFixed = _airBoxSingleConfig.isFixed;
		ShowEffect = _airBoxSingleConfig.ShowEffect;
		DirCenterPos = _airBoxSingleConfig.dirCenterPos.ToVector3();
		PlayerBlockType = _airBoxSingleConfig.PlayerBlockType;
		MonsterBlockType = _airBoxSingleConfig.MonsterBlockType;
		FirendTeamBlockType = _airBoxSingleConfig.FirendTeamBlockType;
		EnemyTeamBlockType = _airBoxSingleConfig.EnemyTeamBlockType;
	}

	private void InitTrans(Transform _parent)
	{
		Transform transform = base.transform;
		if (null != _parent)
		{
			transform.parent = _parent;
		}
		transform.position = mAirBoxSingleConfig.position.ToVector3();
		transform.rotation = Quaternion.Euler(mAirBoxSingleConfig.euler.ToVector3());
		transform.localScale = mAirBoxSingleConfig.scale.ToVector3();
		for (int i = 0; i < base.transform.childCount; i++)
		{
			GameObject gameObject = base.transform.GetChild(i).gameObject;
			if (!gameObject.activeSelf)
			{
				gameObject.SetActive(value: true);
			}
		}
		mBoxCollider = GetComponent<BoxCollider>();
		mBoxCollider.center = Vector3.zero;
		mBoxCollider.size = new Vector3(10f, 1f, 10f);
	}

	private void InitEffectController()
	{
		mEffectController = GetComponentInChildren<AirWallEffectController>();
		if (null == mEffectController)
		{
			return;
		}
		if (!ShowEffect || PlayerBlockType == AirBoxBlockType.NotBlock)
		{
			mEffectController.gameObject.SetActive(value: false);
			return;
		}
		if (!mEffectController.gameObject.activeSelf)
		{
			mEffectController.gameObject.SetActive(value: true);
		}
		if (PlayerBlockType == AirBoxBlockType.BothBlock)
		{
			mEffectController.OnOpen(m_TillingScale, m_TillingOffset, singleForward: false);
			return;
		}
		float num = Vector3.Dot(DirCenterPos - transform.position, transform.up);
		if (PlayerBlockType == AirBoxBlockType.OnlyEnter)
		{
			if (num < 0f)
			{
				transform.Rotate(Vector3.forward, 180f);
			}
		}
		else if (num > 0f)
		{
			transform.Rotate(Vector3.forward, 180f);
		}
		mEffectController.OnOpen(m_TillingScale, m_TillingOffset, singleForward: true);
	}

	public void ClearData()
	{
		IsFixed = false;
		GroupID = 0;
		SubIndex = 0;
		TeamId = -1;
		IsCheckBox = false;
	}
}
