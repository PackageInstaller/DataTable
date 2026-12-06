using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cinemachine;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering.PostProcessing;

public class ConstructScenceCtrl : HotBehaviour
{
	public Transform PlatformParent;

	public GameObject Lights;

	public MeshRenderer Water;

	public GameObject sceneRoot;

	public GameObject PlatformCamera;

	private CallbackString _callbakc;

	[SerializeField]
	public CineCameraCtrl _cineCameraCtrl;

	[SerializeField]
	private Camera _debugCamera;

	private Camera _mainCamera;

	private Transform _ppCameraTransform;

	private Vector2 _lastMousePos;

	private bool _isViewing;

	private Material _skyMat;

	private static ConstructScenceCtrl _inst;

	public SceneTimeType timeType;

	public Color fogMorning = new Color(189f / 255f, 0.8705882f, 243f / 255f);

	public Color fogNoon = new Color(189f / 255f, 0.8705882f, 243f / 255f);

	public Color fogNight = new Color(0.3411765f, 0.4156863f, 148f / 255f);

	public Color fogEvening = new Color(0.3411765f, 0.4156863f, 148f / 255f);

	public float CardModelMoveSpeed = 1f;

	private GameObject _nowLight;

	private bool _isFree;

	private CallBackBool _closeFree;

	private PlatformType _selectType;

	private Sequence _sqcard;

	private Color _platformColor;

	private string _eveningColor = "#8DA8BA";

	private string _nowSeaMesh = "Scenes/Construct/Materials/Sea_Construct_morning.mat";

	private float _normalCardLight = 1f;

	private List<int> _waitRemoveCards = new List<int>();

	private bool _isMoveIn;

	private Coroutine _asynPowerOil;

	public static ConstructScenceCtrl inst
	{
		[CompilerGenerated]
		get
		{
			return _inst;
		}
	}

	public Dictionary<PlatformType, Building> _dicBuilds { get; protected set; } = new Dictionary<PlatformType, Building>();

	private void OnEnable()
	{
		ClientCache.GetInfrasContainer().OnPlatfromDutyPosChanged += RefreshModels;
		ClientCache.GetInfrasContainer().OnPlatfromChildCardChanged += RefreshItemInfo;
		ClientCache.GetInfrasContainer().OnHideCardTalk += HideAllTalkTip;
	}

	private void OnDisable()
	{
		ClientCache.GetInfrasContainer().OnPlatfromDutyPosChanged -= RefreshModels;
		ClientCache.GetInfrasContainer().OnPlatfromChildCardChanged -= RefreshItemInfo;
		ClientCache.GetInfrasContainer().OnHideCardTalk += HideAllTalkTip;
	}

	public void Init(CallbackString callbakc, CallBackBool closeFree)
	{
		_callbakc = callbakc;
		_closeFree = closeFree;
		timeType = SceneTimeType.no;
		_dicBuilds.Clear();
		_selectType = PlatformType.No;
		_inst = this;
		HotQualitySetting.ShadowSetting();
	}

	public void RefreshModels()
	{
		if (!_isMoveIn || _selectType == PlatformType.Refinery || _selectType == PlatformType.Transport)
		{
			return;
		}
		Dictionary<int, PlatformDutyPosInfo> dutyPosInfo = InfrastructController.Inst.GetPlatformData(_selectType).DutyPosInfo;
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, InfrasBaseUnitCtrl> dicInfrasUnitCtrl in InfrasUnitManager.Inst.DicInfrasUnitCtrls)
		{
			if (dicInfrasUnitCtrl.Value._isAppend)
			{
				continue;
			}
			int key = dicInfrasUnitCtrl.Key;
			if (_waitRemoveCards.Contains(key))
			{
				continue;
			}
			bool flag = false;
			foreach (KeyValuePair<int, PlatformDutyPosInfo> item in dutyPosInfo)
			{
				if (item.Value.CardId == key)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				list.Add(key);
			}
		}
		bool flag2 = false;
		HideAllTalkTip(0);
		_waitRemoveCards.Clear();
		_waitRemoveCards.AddRange(list);
		foreach (int item2 in list)
		{
			_dicBuilds.get_Item(_selectType).RemoveCard(item2);
			CardBaseModel cardByCardId = CardManager.Inst.GetCardByCardId(item2);
			if (cardByCardId.SkinInfo.InfrasAppendCardId != 0 && InfrasUnitManager.Inst.DicInfrasUnitCtrls.ContainsKey(cardByCardId.SkinInfo.InfrasAppendCardId))
			{
				_dicBuilds.get_Item(_selectType).RemoveCard(cardByCardId.SkinInfo.InfrasAppendCardId);
			}
			if (!flag2)
			{
				ClientCache.GetInfrasContainer().DispatchOnShowCardTalk(item2, 47);
				flag2 = true;
			}
		}
		foreach (KeyValuePair<int, PlatformDutyPosInfo> item3 in dutyPosInfo)
		{
			int cardId = item3.Value.CardId;
			if (cardId == 0 || InfrasUnitManager.Inst.DicInfrasUnitCtrls.ContainsKey(cardId))
			{
				continue;
			}
			CardBaseModel cardByCardId2 = CardManager.Inst.GetCardByCardId(cardId);
			if (!(WMResources.Load<GameObject>(cardByCardId2.SkinInfo.InfrasModelPath) == null))
			{
				int index = _dicBuilds.get_Item(_selectType).ReturnRandomIndex();
				InfrasBaseUnitCtrl infrasBaseUnitCtrl = InfrasUnitManager.CreateCardCorpUnit(cardByCardId2, _dicBuilds.get_Item(_selectType).transform, _dicBuilds.get_Item(_selectType).ReturnRandomPos(cardId, index), index);
				float modelSize = GetModelSize(_selectType, infrasBaseUnitCtrl.transform.localPosition.y);
				infrasBaseUnitCtrl.transform.localScale = Vector3.one * modelSize;
				infrasBaseUnitCtrl.ChangeNormalLight(_normalCardLight);
				if (cardByCardId2.SkinInfo.InfrasAppendCardId != 0)
				{
					InfrasBaseUnitCtrl infrasBaseUnitCtrl2 = InfrasUnitManager.CreateCardAppendCorpUnit(cardByCardId2.SkinInfo.InfrasAppendCardId, cardByCardId2.SkinId, _dicBuilds.get_Item(_selectType).transform, _dicBuilds.get_Item(_selectType).ReturnRandomPos(cardId, index), index);
					float modelSize2 = GetModelSize(_selectType, infrasBaseUnitCtrl.transform.localPosition.y);
					infrasBaseUnitCtrl2.transform.localScale = Vector3.one * modelSize2;
					infrasBaseUnitCtrl2.ChangeNormalLight(_normalCardLight);
				}
				if (!flag2)
				{
					ClientCache.GetInfrasContainer().DispatchOnShowCardTalk(cardId, 48);
					flag2 = true;
				}
			}
		}
	}

	private void RefreshItemInfo(int platformId, int childId)
	{
		if (!_isMoveIn || platformId != (int)_selectType || (_selectType != PlatformType.Refinery && _selectType != PlatformType.Transport))
		{
			return;
		}
		Dictionary<int, PlatformChildData> childDataDic = InfrastructController.Inst.GetPlatformData(_selectType).ChildDataDic;
		List<int> list = new List<int>();
		bool flag = false;
		foreach (KeyValuePair<int, InfrasBaseUnitCtrl> dicInfrasUnitCtrl in InfrasUnitManager.Inst.DicInfrasUnitCtrls)
		{
			if (dicInfrasUnitCtrl.Value._isAppend)
			{
				continue;
			}
			int key = dicInfrasUnitCtrl.Key;
			if (_waitRemoveCards.Contains(key))
			{
				continue;
			}
			bool flag2 = false;
			foreach (KeyValuePair<int, PlatformChildData> item in childDataDic)
			{
				if (flag2)
				{
					break;
				}
				foreach (KeyValuePair<int, PlatformDutyPosInfo> dutyPosInfo in item.Value.DutyPosInfos)
				{
					if (dutyPosInfo.Value.CardId == key)
					{
						flag2 = true;
						break;
					}
				}
			}
			if (!flag2)
			{
				list.Add(key);
			}
		}
		HideAllTalkTip(0);
		_waitRemoveCards.Clear();
		_waitRemoveCards.AddRange(list);
		foreach (int item2 in list)
		{
			_dicBuilds.get_Item(_selectType).RemoveCard(item2);
			CardBaseModel cardByCardId = CardManager.Inst.GetCardByCardId(item2);
			if (cardByCardId.SkinInfo.InfrasAppendCardId != 0 && InfrasUnitManager.Inst.DicInfrasUnitCtrls.ContainsKey(cardByCardId.SkinInfo.InfrasAppendCardId))
			{
				_dicBuilds.get_Item(_selectType).RemoveCard(cardByCardId.SkinInfo.InfrasAppendCardId);
			}
			if (!flag)
			{
				ClientCache.GetInfrasContainer().DispatchOnShowCardTalk(item2, 47);
				flag = true;
			}
		}
		foreach (KeyValuePair<int, PlatformChildData> item3 in childDataDic)
		{
			foreach (KeyValuePair<int, PlatformDutyPosInfo> dutyPosInfo2 in item3.Value.DutyPosInfos)
			{
				int cardId = dutyPosInfo2.Value.CardId;
				if (cardId == 0 || InfrasUnitManager.Inst.DicInfrasUnitCtrls.ContainsKey(cardId))
				{
					continue;
				}
				CardBaseModel cardByCardId2 = CardManager.Inst.GetCardByCardId(cardId);
				if (!(WMResources.Load<GameObject>(cardByCardId2.SkinInfo.InfrasModelPath) == null))
				{
					int index = _dicBuilds.get_Item(_selectType).ReturnRandomIndex();
					InfrasBaseUnitCtrl infrasBaseUnitCtrl = InfrasUnitManager.CreateCardCorpUnit(cardByCardId2, _dicBuilds.get_Item(_selectType).transform, _dicBuilds.get_Item(_selectType).ReturnRandomPos(cardId, index), index);
					float modelSize = GetModelSize(_selectType, infrasBaseUnitCtrl.transform.localPosition.y);
					infrasBaseUnitCtrl.transform.localScale = Vector3.one * modelSize;
					infrasBaseUnitCtrl.ChangeNormalLight(_normalCardLight);
					if (cardByCardId2.SkinInfo.InfrasAppendCardId != 0)
					{
						InfrasBaseUnitCtrl infrasBaseUnitCtrl2 = InfrasUnitManager.CreateCardAppendCorpUnit(cardByCardId2.SkinInfo.InfrasAppendCardId, cardByCardId2.SkinId, _dicBuilds.get_Item(_selectType).transform, _dicBuilds.get_Item(_selectType).ReturnRandomPos(cardId, index), index);
						float modelSize2 = GetModelSize(_selectType, infrasBaseUnitCtrl.transform.localPosition.y);
						infrasBaseUnitCtrl2.transform.localScale = Vector3.one * modelSize2;
						infrasBaseUnitCtrl2.ChangeNormalLight(_normalCardLight);
					}
					if (!flag)
					{
						ClientCache.GetInfrasContainer().DispatchOnShowCardTalk(cardId, 48);
						flag = true;
					}
				}
			}
		}
	}

	public void HideAllTalkTip(int hideCardId)
	{
		if (_waitRemoveCards.Count == 0)
		{
			return;
		}
		List<int> list = new List<int>(_waitRemoveCards);
		foreach (int item in list)
		{
			if (!_isMoveIn)
			{
				break;
			}
			InfrasUnitManager.Inst.RemoveUnitCtrl(item);
			CardBaseModel cardByCardId = CardManager.Inst.GetCardByCardId(item);
			if (cardByCardId.SkinInfo.InfrasAppendCardId != 0 && InfrasUnitManager.Inst.DicInfrasUnitCtrls.ContainsKey(cardByCardId.SkinInfo.InfrasAppendCardId))
			{
				InfrasUnitManager.Inst.RemoveUnitCtrl(cardByCardId.SkinInfo.InfrasAppendCardId);
			}
		}
		_waitRemoveCards.Clear();
	}

	public void LoadPlatform(PlatformType type)
	{
		if (_dicBuilds.ContainsKey(type))
		{
			_dicBuilds.get_Item(type).gameObject.SetActive(value: true);
			_dicBuilds.get_Item(type).ChangeAllColor(_platformColor, _nowSeaMesh);
			return;
		}
		string path = "Scenes/Construct/module/" + Define.PlatformPath.get_Item(type);
		GameObject gameObject = UnityEngine.Object.Instantiate(WMResources.Load<GameObject>(path));
		gameObject.transform.SetParent(PlatformParent);
		gameObject.transform.localPosition = Vector3.zero;
		Building hotComponent = gameObject.GetHotComponent<Building>();
		hotComponent.Init();
		hotComponent.ChangeAllColor(_platformColor, _nowSeaMesh);
		_dicBuilds.Add(type, hotComponent);
	}

	public Building GetBuilding()
	{
		if (!_dicBuilds.ContainsKey(_selectType))
		{
			return null;
		}
		return _dicBuilds.get_Item(_selectType);
	}

	public void HidePlatform(PlatformType type)
	{
		_dicBuilds.get_Item(type).gameObject.SetActive(value: false);
	}

	private void Awake()
	{
		GuestureCtrl.onPointDownUp = (GuestureCtrl.OnPointerDownUp)Delegate.Combine(GuestureCtrl.onPointDownUp, new GuestureCtrl.OnPointerDownUp(OnScreenDownUp));
		GuestureCtrl.onPointDrag = (GuestureCtrl.OnPointerDrag)Delegate.Combine(GuestureCtrl.onPointDrag, new GuestureCtrl.OnPointerDrag(OnScreenDrag));
		_debugCamera.gameObject.SetActive(value: false);
		UIRootCtrl.inst.Open3DCamera();
		_mainCamera = UIRootCtrl.inst.defaultCamera;
		_ppCameraTransform = _mainCamera.transform.Find("CameraUnit");
		UIRootCtrl.inst.defaultCamera.clearFlags = CameraClearFlags.Skybox;
		CameraSetup();
		for (int i = 0; i < Lights.transform.childCount; i++)
		{
			Lights.transform.GetChild(i).gameObject.SetActive(value: false);
		}
	}

	private void Start()
	{
		SelectTime();
		_skyMat = new Material(RenderSettings.skybox);
		_skyMat.DOFloat(360f, "_Rotation", 600f).SetEase(Ease.Linear).SetLoops(-1);
		RenderSettings.skybox = _skyMat;
	}

	private void OnDestroy()
	{
		if (UIRootCtrl.inst.defaultCamera != null)
		{
			UIRootCtrl.inst.defaultCamera.clearFlags = CameraClearFlags.Color;
		}
		GuestureCtrl.onPointDownUp = (GuestureCtrl.OnPointerDownUp)Delegate.Remove(GuestureCtrl.onPointDownUp, new GuestureCtrl.OnPointerDownUp(OnScreenDownUp));
		GuestureCtrl.onPointDrag = (GuestureCtrl.OnPointerDrag)Delegate.Remove(GuestureCtrl.onPointDrag, new GuestureCtrl.OnPointerDrag(OnScreenDrag));
		UIRootCtrl.inst.Close3DCamera();
		InfrasUnitManager.Inst.RemoveAllUnitCtrl();
		StopModelTick();
	}

	public void OnScreenDownUp(PointerEventData eventData, bool isDown)
	{
		if (isDown)
		{
			if (Input.touchCount <= 1)
			{
				_lastMousePos = Input.mousePosition;
				_isViewing = false;
			}
		}
		else
		{
			if (!_isMoveIn)
			{
				return;
			}
			int mask = LayerMask.GetMask("Default");
			Ray ray = _mainCamera.ScreenPointToRay(Input.mousePosition);
			if (Physics.Raycast(ray, out var hitInfo, 20f, mask))
			{
				InfrasBaseUnitCtrl hotComponent = hitInfo.transform.gameObject.GetHotComponent<InfrasBaseUnitCtrl>();
				if (!(hotComponent == null) && !hotComponent._isAppend)
				{
					int level = hotComponent.model.FitInfo.Level;
					int voiceId = ((!LogicCache.DicCardFitLevelConfig.ContainsKey(level + 1)) ? 50 : 49);
					ClientCache.GetInfrasContainer().DispatchOnShowCardTalk(hotComponent.cardId, voiceId);
				}
			}
		}
	}

	public void OnScreenDrag(PointerEventData eventData)
	{
		if (Input.touchCount > 1)
		{
			return;
		}
		Vector2 vector = (Vector2)Input.mousePosition - _lastMousePos;
		if (_isMoveIn)
		{
			_lastMousePos = Input.mousePosition;
			_cineCameraCtrl.MoveLocalCamera(vector * -0.05f);
			return;
		}
		if (vector.magnitude > 0.1f)
		{
			_isViewing = true;
		}
		if (_isViewing)
		{
			_lastMousePos = Input.mousePosition;
			_cineCameraCtrl.Rotate(new Vector2(vector.x * 0.5f, (0f - vector.y) * 0.5f));
			Vector3 right = _mainCamera.transform.right;
			right.y = 0f;
			right.Normalize();
			Vector3 vector2 = Quaternion.AngleAxis(-90f, Vector3.up) * right;
			Vector3 vector3 = (vector.x * right + vector.y * vector2) * -0.05f;
			_cineCameraCtrl.Move(new Vector2(vector3.x, vector3.z));
		}
	}

	public override void Update()
	{
		Vector3 mousePosition = Input.mousePosition;
		if (mousePosition.x > 0f && mousePosition.y > 0f && mousePosition.x < (float)Screen.width && mousePosition.y < (float)Screen.height)
		{
			float axis = Input.GetAxis("Mouse ScrollWheel");
			float deltaDistance;
			if (axis < 0f)
			{
				deltaDistance = 2f;
			}
			else
			{
				deltaDistance = ((axis != 0f) ? (-2f) : 0f);
			}
			_cineCameraCtrl.Zoom(deltaDistance);
		}
	}

	public void IntoBuilding(PlatformType type)
	{
		LoadPlatform(type);
		if (!_dicBuilds.ContainsKey(type))
		{
			Debug.LogError("No BuildId:" + type);
			return;
		}
		_isMoveIn = true;
		_selectType = type;
		Building building = _dicBuilds.get_Item(type);
		RefreshModels();
		RefreshItemInfo((int)_selectType, 0);
		_cineCameraCtrl.LocalShotCut(PlatformCamera);
		RenderSettings.fog = false;
		StartModelTick();
		if (_callbakc != null)
		{
			_callbakc(building.name);
		}
	}

	private void CameraSetup()
	{
		PostProcessLayer postProcessLayer = _ppCameraTransform.GetComponent<PostProcessLayer>();
		if (postProcessLayer == null)
		{
			postProcessLayer = _mainCamera.gameObject.AddComponent<PostProcessLayer>();
		}
		postProcessLayer.volumeLayer = LayerMask.GetMask("PostProcessing");
		postProcessLayer.enabled = true;
		CinemachineBrain cinemachineBrain = _mainCamera.gameObject.GetComponent<CinemachineBrain>();
		if (cinemachineBrain == null)
		{
			cinemachineBrain = _mainCamera.gameObject.AddComponent<CinemachineBrain>();
		}
		cinemachineBrain.m_DefaultBlend = new CinemachineBlendDefinition(CinemachineBlendDefinition.Style.EaseInOut, 0.6f);
		cinemachineBrain.enabled = true;
		_mainCamera.depthTextureMode |= DepthTextureMode.Depth;
	}

	public void MoveOut()
	{
		_dicBuilds.get_Item(_selectType)?.RemoveAllCard();
		HidePlatform(_selectType);
		StopModelTick();
		_isMoveIn = false;
		InfrasUnitManager.Inst.RemoveAllUnitCtrl();
		_cineCameraCtrl.ResetLocalShot();
		_selectType = PlatformType.No;
		RenderSettings.fog = true;
	}

	public Vector3 GetPlatformPostion(string posId)
	{
		return Vector3.zero;
	}

	public Camera GetMainCamera()
	{
		return _mainCamera;
	}

	public CinemachineVirtualCamera GetPlatformCamera()
	{
		return PlatformCamera.GetComponent<CinemachineVirtualCamera>();
	}

	private IEnumerator TestModelWalk()
	{
		while (true)
		{
			foreach (KeyValuePair<int, InfrasBaseUnitCtrl> dicInfrasUnitCtrl in InfrasUnitManager.Inst.DicInfrasUnitCtrls)
			{
				if (_waitRemoveCards.Contains(dicInfrasUnitCtrl.Key))
				{
					continue;
				}
				AnimState animState = InfrasUnitManager.Inst.ChangeCardState(dicInfrasUnitCtrl.Key);
				if (animState == AnimState.b_walk)
				{
					InfrasBaseUnitCtrl unitModel = dicInfrasUnitCtrl.Value;
					Vector3 randomPos = GetRandomPos(_selectType, unitModel.GetModelIndex(), unitModel.cardId);
					float num = Vector3.Distance(unitModel.transform.localPosition, randomPos);
					if ((randomPos - unitModel.transform.localPosition).x >= 0f)
					{
						unitModel.ChangeFaceTo(FaceTo.Right);
					}
					else
					{
						unitModel.ChangeFaceTo(FaceTo.Left);
					}
					float modelSize = GetModelSize(_selectType, randomPos.y);
					unitModel.transform.DOLocalMove(randomPos, num / CardModelMoveSpeed).OnComplete(() =>
					{
						unitModel.PlayAnim(AnimState.b_idle, 0.2f);
					}).SetEase(Ease.Linear);
					unitModel.transform.DOScale(modelSize, num / CardModelMoveSpeed);
				}
				int num2 = UnityEngine.Random.Range(0, 10);
				if (num2 > 5 && !dicInfrasUnitCtrl.Value._isAppend)
				{
					ClientCache.GetInfrasContainer().DispatchOnShowCardTalk(dicInfrasUnitCtrl.Value.cardId, 49);
				}
			}
			SceneTimeType nextTimeType = LoginScene.SelectBg();
			if (nextTimeType != timeType)
			{
				SelectTime();
			}
			yield return new WaitForSecondsRealtime(20f);
		}
	}

	public void StartModelTick()
	{
		if (_asynPowerOil != null)
		{
			StopCoroutine(_asynPowerOil);
		}
		_asynPowerOil = StartCoroutine(TestModelWalk());
	}

	private void StopModelTick()
	{
		if (_asynPowerOil != null)
		{
			StopCoroutine(_asynPowerOil);
			_asynPowerOil = null;
		}
	}

	private void SelectTime()
	{
		switch (LoginScene.SelectBg())
		{
		case SceneTimeType.evening:
			Evening();
			break;
		case SceneTimeType.morning:
			Morning();
			break;
		case SceneTimeType.noon:
			Noon();
			break;
		case SceneTimeType.night:
			Night();
			break;
		default:
			Evening();
			break;
		}
	}

	public void Morning()
	{
		if (timeType != SceneTimeType.morning)
		{
			if (_nowLight != null)
			{
				_nowLight.SetActive(value: false);
			}
			ColorUtility.TryParseHtmlString("#FFFFFF", out _platformColor);
			_nowLight = Lights.transform.Find("Morning_lit").gameObject;
			_nowLight.SetActive(value: true);
			timeType = SceneTimeType.morning;
			Material mat = WMResources.Load<Material>("Scenes/Construct/Materials/Water_Construct_morning.mat");
			_nowSeaMesh = "Scenes/Construct/Materials/Sea_Construct_morning.mat";
			_normalCardLight = 1f;
			Water.materials[0].CopyPropertiesFromMaterial(mat);
			RenderSettings.skybox = WMResources.Load<Material>("Scenes/Construct/Materials/C_Skybox_morning.mat");
			RenderSettings.fog = true;
			RenderSettings.fogColor = fogMorning;
		}
	}

	public void Noon()
	{
		if (timeType != SceneTimeType.noon)
		{
			if (_nowLight != null)
			{
				_nowLight.SetActive(value: false);
			}
			ColorUtility.TryParseHtmlString("#FFFFFF", out _platformColor);
			_nowLight = Lights.transform.Find("Noon_lit").gameObject;
			_nowLight.SetActive(value: true);
			timeType = SceneTimeType.noon;
			Material mat = WMResources.Load<Material>("Scenes/Construct/Materials/Water_Construct_noon.mat");
			_nowSeaMesh = "Scenes/Construct/Materials/Sea_Construct_noon.mat";
			_normalCardLight = 1f;
			Water.materials[0].CopyPropertiesFromMaterial(mat);
			RenderSettings.skybox = WMResources.Load<Material>("Scenes/Construct/Materials/C_Skybox_noon.mat");
			RenderSettings.fog = true;
			RenderSettings.fogColor = fogNoon;
		}
	}

	public void Night()
	{
		if (timeType != SceneTimeType.night)
		{
			if (_nowLight != null)
			{
				_nowLight.SetActive(value: false);
			}
			ColorUtility.TryParseHtmlString(_eveningColor, out _platformColor);
			_nowLight = Lights.transform.Find("Night_lit").gameObject;
			_nowLight.SetActive(value: true);
			timeType = SceneTimeType.night;
			Material mat = WMResources.Load<Material>("Scenes/Construct/Materials/Water_Construct_night.mat");
			_nowSeaMesh = "Scenes/Construct/Materials/Sea_Construct_night.mat";
			_normalCardLight = 0.8f;
			Water.materials[0].CopyPropertiesFromMaterial(mat);
			RenderSettings.skybox = WMResources.Load<Material>("Scenes/Construct/Materials/C_Skybox_night.mat");
			RenderSettings.fog = true;
			RenderSettings.fogColor = fogNight;
		}
	}

	public void Evening()
	{
		if (timeType != SceneTimeType.evening)
		{
			if (_nowLight != null)
			{
				_nowLight.SetActive(value: false);
			}
			ColorUtility.TryParseHtmlString("#FFFFFF", out _platformColor);
			_nowLight = Lights.transform.Find("Evening_lit").gameObject;
			_nowLight.SetActive(value: true);
			timeType = SceneTimeType.evening;
			Material mat = WMResources.Load<Material>("Scenes/Construct/Materials/Water_Construct_evening.mat");
			_nowSeaMesh = "Scenes/Construct/Materials/Sea_Construct_evening.mat";
			_normalCardLight = 1f;
			Water.materials[0].CopyPropertiesFromMaterial(mat);
			RenderSettings.skybox = WMResources.Load<Material>("Scenes/Construct/Materials/C_Skybox_evening.mat");
			RenderSettings.fog = true;
			RenderSettings.fogColor = fogEvening;
		}
	}

	public void OnlySeeScene()
	{
		_isFree = true;
		_cineCameraCtrl.GlobalShotCut(CineCameraCtrl.GlobalCameraType.Surround);
	}

	private void CheckCameraDepth()
	{
		if (HotQualitySetting.CurQualityLevel == QualityLevel.Low)
		{
			_mainCamera.depthTextureMode = DepthTextureMode.None;
		}
		else
		{
			_mainCamera.depthTextureMode |= DepthTextureMode.Depth;
		}
	}

	public void HideScene(bool hide)
	{
		sceneRoot.SetActive(!hide);
		if (hide)
		{
			_mainCamera.clearFlags = CameraClearFlags.Color;
		}
		else
		{
			_mainCamera.clearFlags = CameraClearFlags.Skybox;
		}
	}

	public Vector3 GetRandomPos(PlatformType type, int index, int cardId)
	{
		if (!_dicBuilds.ContainsKey(type))
		{
			Debug.LogError("No BuildId:" + type);
			return Vector3.zero;
		}
		Building building = _dicBuilds.get_Item(type);
		return building.ReturnRandomPos(cardId, index);
	}

	public float GetModelSize(PlatformType type, float posY)
	{
		float result = 1f;
		if (!_dicBuilds.ContainsKey(type))
		{
			Debug.LogError("No BuildId:" + type);
			return result;
		}
		Building building = _dicBuilds.get_Item(type);
		return building.ReturnModelSize(posY);
	}
}
