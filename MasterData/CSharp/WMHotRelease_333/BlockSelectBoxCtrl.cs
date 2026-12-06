using System.Runtime.CompilerServices;
using Cinemachine;
using UnityEngine;

public class BlockSelectBoxCtrl : HotBehaviour
{
	private Camera _mapCamera;

	private Camera _uiCamera;

	private RectTransform _parent;

	private Transform _rectTransform;

	private bool _selectOn;

	private Transform _blockCenter;

	public float STANDARD_FOV = 8.5f;

	public float STANDARD_DISTANCE = 17.5f;

	public float STANDARD_RATIO = 1f;

	public static BlockSelectBoxCtrl inst
	{
		[CompilerGenerated]
		get
		{
			return BaseBattleScene.inst.blockSelectBoxCtrl;
		}
	}

	private void OnEnable()
	{
		CinemachineCore.CameraUpdatedEvent.AddListener(UpdatePosition);
		BattleEventSystem.Inst.AddEventListener(136, OnCheckAutoBattleChange, this);
	}

	private void OnDisable()
	{
		CinemachineCore.CameraUpdatedEvent.RemoveListener(UpdatePosition);
		BattleEventSystem.Inst.RemoveEventListener(136, OnCheckAutoBattleChange, this);
	}

	public static BlockSelectBoxCtrl Create(Transform parent)
	{
		Transform transform = Common.AddChild(parent, "Effect/BattleFieldEffect/map_detail_1_1");
		BlockSelectBoxCtrl blockSelectBoxCtrl = transform.gameObject.AddHotComponent<BlockSelectBoxCtrl>();
		blockSelectBoxCtrl.Init();
		return blockSelectBoxCtrl;
	}

	private void Init()
	{
		_parent = transform.parent.GetComponent<RectTransform>();
		_rectTransform = transform;
		gameObject.SetActive(value: false);
		_mapCamera = UIRootCtrl.inst.defaultCamera;
		_uiCamera = UIRootCtrl.inst.uiCamera;
	}

	public void SelectBlock(BlockUnitCtrl block)
	{
		if (block.blockView == null)
		{
			Debug.LogError("???????????????????? block.blockView == null");
			return;
		}
		_blockCenter = block.blockView.selectCenter;
		_selectOn = true;
		gameObject.SetActive(value: false);
		gameObject.SetActive(value: true);
	}

	public void CancelSelect()
	{
		_selectOn = false;
		_rectTransform.localPosition = Define.HIDE_POS;
		gameObject.SetActive(value: false);
	}

	private void UpdatePosition(CinemachineBrain cine)
	{
		if (_selectOn && !(_blockCenter == null))
		{
			Vector3 vector = RectTransformUtility.WorldToScreenPoint(_mapCamera, _blockCenter.position);
			Vector2 localPoint = Vector2.zero;
			RectTransformUtility.ScreenPointToLocalPointInRectangle(_parent, vector, _uiCamera, out localPoint);
			_rectTransform.localPosition = localPoint;
			UpdateScale();
		}
	}

	private void UpdateScale()
	{
		float num = Vector3.Distance(_blockCenter.position, GameCamera.inst.position);
		float num2 = (float)Screen.height / (float)Screen.width;
		if (num2 < STANDARD_RATIO)
		{
			num2 = STANDARD_RATIO;
		}
		float fov = GameCamera.inst.fov;
		transform.localScale = STANDARD_DISTANCE / num * (num2 / STANDARD_RATIO) * (STANDARD_FOV / fov) * Vector3.one;
	}

	private void OnCheckAutoBattleChange(int eventId, IParam param)
	{
		CancelSelect();
	}
}
