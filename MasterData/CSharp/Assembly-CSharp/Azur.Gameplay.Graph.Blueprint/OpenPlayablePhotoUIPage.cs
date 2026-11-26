using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.Azur.WorldHud;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Color("FBFF88")]
[Name("打开相机玩法界面", 0)]
[Category("世界/玩法")]
[Description("设置虚拟相机的id，虚拟相机限制角度，目标点位置")]
public class OpenPlayablePhotoUIPage : WorldFlowNode
{
	private FlowOutput m_SuccessOut;

	private FlowOutput m_FailOut;

	private Flow m_Flow;

	private bool m_IsStop = true;

	private EntityHandle m_TargetEntity;

	private bool m_KiboAlertHudRegistered;

	private Transform m_KiboAlertHudAnchor;

	[Name("发现文字提示", 0)]
	public BBParameter<string> inRangeKey;

	[Name("未发现文字提示", 0)]
	public BBParameter<string> outRangeKey;

	[Name("玩法标题文本", 0)]
	public BBParameter<string> titleKey;

	public BBParameter<List<int>> playableObjectList;

	public BBParameter<List<float>> cameraAngleList;

	public BBParameter<List<float>> cameraOffsetList;

	public BBParameter<List<float>> cameraFovRangeList;

	public BBParameter<Vector3> targetPos;

	public BBParameter<float> distanceLimit;

	[Name("指定合法相机，没有填0", 0)]
	public BBParameter<int> validCameraIndex;

	[Name("校准角度，默认为4.5度", 0)]
	public BBParameter<float> calibrationAngle;

	public BBParameter<string> playableObjectTag;

	[Name("相机旋转速度,就是触摸的速度", 0)]
	public BBParameter<float> cameraRotateSpeed = 4f;

	[Name("相机移动速度，右下角按钮速度", 0)]
	public BBParameter<float> cameraMoveSpeed = 0.1f;

	private static string DEFAULT_IN_RANGE_KEY = "notice_umi_discovered_02";

	private static string DEFAULT_OUT_RANGE_KEY = "notice_umi_lookingfor";

	private static string DEFAULT_TITLE_KEY = "notice_umi_lookingfor_02";

	private static readonly Vector3 DefaultKiboAlertHudOffset = new Vector3(0f, 1f, 0f);

	[Name("警戒HUD位置偏移", 0)]
	public BBParameter<Vector3> kiboAlertHudOffset = new BBParameter<Vector3>(DefaultKiboAlertHudOffset);

	protected override void RegisterPorts()
	{
		FlowOutput o = AddFlowOutput("Out");
		m_SuccessOut = AddFlowOutput("SuccessCallback");
		m_FailOut = AddFlowOutput("FailCallback");
		ValueInput<EntityHandle> targetEntity = AddValueInput<EntityHandle>("TargetEntity");
		AddFlowInput("In", (Flow f) =>
		{
			m_IsStop = false;
			m_Flow = f;
			if (targetEntity == null || targetEntity.value == null || targetEntity.value.entity == null)
			{
				MJLog.LogError("打开相机玩法界面失败，请检查目标实体是否正确", ELogModule.Playable);
				OnPhotoCall(success: false);
				m_IsStop = true;
			}
			else
			{
				m_TargetEntity = targetEntity.value;
				PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
				if (playableUnit == null)
				{
					OnPhotoCall(success: false);
					m_IsStop = true;
				}
				else
				{
					List<PlayableObject> list = playableUnit.FindPlayableObjects(playableObjectTag.value);
					List<int> list2 = new List<int>();
					foreach (PlayableObject item4 in list)
					{
						list2.Add(item4.id);
					}
					List<string> list3 = new List<string>();
					string item = (string.IsNullOrEmpty(inRangeKey.value) ? DEFAULT_IN_RANGE_KEY : inRangeKey.value);
					string item2 = (string.IsNullOrEmpty(outRangeKey.value) ? DEFAULT_OUT_RANGE_KEY : outRangeKey.value);
					string item3 = (string.IsNullOrEmpty(titleKey.value) ? DEFAULT_TITLE_KEY : titleKey.value);
					list3.Add(item);
					list3.Add(item2);
					list3.Add(item3);
					if (targetEntity.value.entity is WorldEntity worldEntity)
					{
						Vector3 value = targetPos.value;
						TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(worldEntity.worldData.spawnerId);
						if (data != null)
						{
							float num = ((data.objHeight == 0f) ? 0.5f : (data.objHeight * 0.5f));
							value += Vector3.up * num;
						}
						BiologyAvatar biologyAvatar = worldEntity.model?.Get<BiologyAvatar>();
						if (biologyAvatar != null && playableObjectList.value.Contains(validCameraIndex.value))
						{
							PlayableObject playableObject2 = playableUnit.FindPlayableObject(validCameraIndex.value);
							if (playableObject2 != null)
							{
								Vector3 pos = playableObject2.Pos;
								float magnitude = (worldEntity.data.transform.position - pos).magnitude;
								float magnitude2 = biologyAvatar.shadow.characterBounds.extents.magnitude;
								calibrationAngle = Mathf.Atan(magnitude2 / magnitude) * 57.29578f;
								if (calibrationAngle.value < 1f)
								{
									calibrationAngle = 1f;
								}
							}
						}
						GameObject gameObject = worldEntity.transform.gameObject;
						OpenPhotoPage(list3, playableUnit.id, list2, value, gameObject);
						o.Call(f);
					}
					else
					{
						MJLog.LogError("打开相机玩法界面失败，乌咪拍照玩法目标必须是WorldEntity", ELogModule.Playable);
						OnPhotoCall(success: false);
						m_IsStop = true;
					}
				}
			}
		});
	}

	private void OpenPhotoPage(List<string> stringKeys, int playableId, List<int> playableObjIds, Vector3 tempTargetPos, GameObject go)
	{
		PagePhotographPlayableOption pagePhotographPlayableOption = ClassManager.Get<PagePhotographPlayableOption>();
		pagePhotographPlayableOption.OnReset();
		pagePhotographPlayableOption.keyInRange = ((stringKeys.Count > 0) ? stringKeys.get_Item(0) : DEFAULT_IN_RANGE_KEY);
		pagePhotographPlayableOption.keyOutRange = ((stringKeys.Count > 1) ? stringKeys.get_Item(1) : DEFAULT_OUT_RANGE_KEY);
		pagePhotographPlayableOption.keyTitle = ((stringKeys.Count > 2) ? stringKeys.get_Item(2) : DEFAULT_TITLE_KEY);
		pagePhotographPlayableOption.targetPos = tempTargetPos;
		pagePhotographPlayableOption.targetGo = go;
		pagePhotographPlayableOption.isSearchTarget = true;
		pagePhotographPlayableOption.photoCallback = OnPhotoCall;
		pagePhotographPlayableOption.targetAlertCallback = SetItemAlert;
		pagePhotographPlayableOption.cameraRotateSpeed = cameraRotateSpeed.value;
		pagePhotographPlayableOption.cameraMoveSpeed = cameraMoveSpeed.value;
		pagePhotographPlayableOption.playableObjectList.AddRange(playableObjIds);
		pagePhotographPlayableOption.playableId = playableId;
		pagePhotographPlayableOption.cameraAngleList.AddRange(cameraAngleList.value);
		pagePhotographPlayableOption.cameraOffsetList.AddRange(cameraOffsetList.value);
		pagePhotographPlayableOption.cameraFovRangeList.AddRange(cameraFovRangeList.value);
		pagePhotographPlayableOption.otherParams.Add(distanceLimit.value);
		pagePhotographPlayableOption.otherParams.Add(validCameraIndex.value);
		pagePhotographPlayableOption.otherParams.Add(calibrationAngle.value);
		pagePhotographPlayableOption.otherParams.Add(cameraRotateSpeed.value);
		pagePhotographPlayableOption.otherParams.Add(cameraMoveSpeed.value);
		UIManager.Open("pagePhotographPlayable", pagePhotographPlayableOption);
	}

	private void OnPhotoCall(bool success)
	{
		if (!m_IsStop)
		{
			ReleaseItemAlertHud();
			if (success)
			{
				m_SuccessOut.Call(m_Flow);
			}
			else
			{
				m_FailOut.Call(m_Flow);
			}
		}
	}

	protected override void OnStop()
	{
		ReleaseItemAlertHud();
		m_IsStop = true;
		UIManager.Close("pagePhotographPlayable");
		m_TargetEntity = null;
	}

	private void SetItemAlert(bool isAlert)
	{
	}

	private static void SetItemAlertVisible(WorldItemEntity targetWorldItem, bool visible)
	{
		if (targetWorldItem != null)
		{
			CommonArgs commonArgs = ClassManager.Get<CommonArgs>();
			commonArgs.SetValue("hudType", WorldHudDefine.EWorldHudType.ItemAlert);
			commonArgs.SetValue("show", visible);
			commonArgs.SetValue("reason", WorldHudDefine.EHudHideReason.Blueprint);
			targetWorldItem.Transmit(ETransmitType.ShowHud, commonArgs);
		}
	}

	private static void SetItemAlertHudDistanceHide(WorldItemEntity targetWorldItem, bool disable)
	{
	}

	private void ReleaseItemAlertHud()
	{
	}
}
