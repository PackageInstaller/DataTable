using CSnap.Core;
using CustomGamePlay;
using CustomGamePlay.MessageService;
using Entitas;
using UnityEngine;

namespace CSnap.Client;

public class RoleHudLogicSocket : RoleBaseLogicSocket
{
	[SerializeField]
	[Header("缩放比例")]
	private float normalScale = 0.06f;

	[SerializeField]
	[Header("左侧转向补偿")]
	private float minOffsetAngle = -40f;

	[SerializeField]
	[Header("左侧转向补偿")]
	private float maxOffsetAngle = 40f;

	[SerializeField]
	[Header("控制平滑程度")]
	private float smoothTime = 0.1f;

	private bool m_hasHud;

	private bool m_isAim;

	private PlayerHUDInfo3DController m_hudController;

	private Transform m_consultTrans;

	private HumanoidFsmParameter m_humanoidFsm;

	private CameraControllerComponent m_cameraControllerComponent;

	private float rotationVelocity;

	public bool BMeshLoadComplete { get; private set; }

	protected override void OnInit()
	{
		World.GetService<IMessageSystem>("MessageService").AddListenerCB<uint, uint>(8100u, OnCameraFollowEntityChanged);
		Signals.Get<OnPlayerHudSettingChange>().AddListener(ShowOrHidePlayerHud);
	}

	protected override void OnShutDown()
	{
		World.GetService<IMessageSystem>("MessageService").RemoveListenerCB<uint, uint>(8100u, OnCameraFollowEntityChanged);
		Signals.Get<OnPlayerHudSettingChange>().RemoveListener(ShowOrHidePlayerHud);
		BMeshLoadComplete = false;
		CloseAllHud();
	}

	public void OnMeshLoadComplete()
	{
		BMeshLoadComplete = true;
		OpenAllHud();
	}

	protected override void OnVisual(bool enable)
	{
		if (m_hasHud)
		{
			UpdateHudVisibility(force: true);
		}
	}

	protected override void OnMonoUpdate(float dt)
	{
		if (m_hasHud)
		{
			UpdateHudTransform(dt);
			UpdateHudVisibility();
		}
	}

	public void OpenAllHud()
	{
		MonoSingleton<UIViewManager>.Instance.ShowAIHud(Entity);
		ShowOrHidePlayerHud();
	}

	public void CloseAllHud()
	{
		MonoSingleton<UIViewManager>.Instance.CloseAIHud(Entity);
		ShowOrHidePlayerHud(isShow: false, immediately: true);
	}

	private void ShowOrHidePlayerHud()
	{
		Entity entity = World.GetEntity(World.GetSingletonComponent<FastToolComponent>().CameraEntityId);
		if (entity != null)
		{
			uint currentCameraOwnerEntityId = entity.GetComponent<CameraInfoComponent>().CurrentCameraOwnerEntityId;
			ShowOrHidePlayerHud(currentCameraOwnerEntityId);
		}
	}

	private void ShowOrHidePlayerHud(uint curShowRoleEntityId, bool immediately = false)
	{
		if (MonoSingleton<GameSettingManager>.Instance.s_PlayerHudEnabled > 0 && curShowRoleEntityId != 0 && Entity.ID == curShowRoleEntityId)
		{
			ShowOrHidePlayerHud(isShow: true, immediately);
		}
		else
		{
			ShowOrHidePlayerHud(isShow: false, immediately);
		}
	}

	private void ShowOrHidePlayerHud(bool isShow, bool immediately)
	{
		if (isShow)
		{
			if (m_hasHud)
			{
				return;
			}
			if (m_consultTrans == null)
			{
				RolePawnAvatarLoaderLogicSocket rolePawnAvatarLoaderLogicSocket = EntityActor.FindLogicSocket<RolePawnAvatarLoaderLogicSocket>();
				m_consultTrans = rolePawnAvatarLoaderLogicSocket.FindTransformFromAvatarMesh("Head");
				if (m_consultTrans == null)
				{
					return;
				}
			}
			UI3dScreenController uI3dScreenController = MonoSingleton<UI3dViewManager>.Instance.Open3dUI(Entity.ID, 1, m_consultTrans);
			if (uI3dScreenController != null)
			{
				m_hudController = uI3dScreenController as PlayerHUDInfo3DController;
				m_hasHud = true;
				m_isAim = false;
				(World?.GetService<IMessageSystem>("MessageService")).AddListenerCB<FAimStateChangeInfo>(8005u, PlayerChangeAimState);
				m_hudController.transform.localPosition = Vector3.zero;
				m_hudController.transform.localEulerAngles = Vector3.zero;
				m_hudController.transform.localScale = Vector3.one * normalScale;
			}
		}
		else if (m_hasHud)
		{
			m_hasHud = false;
			m_hudController = null;
			m_consultTrans = null;
			MonoSingleton<UI3dViewManager>.Instance.Close3dUI(Entity.ID, immediately);
			(World?.GetService<IMessageSystem>("MessageService"))?.RemoveListenerCB<FAimStateChangeInfo>(8005u, PlayerChangeAimState);
		}
	}

	private void UpdateHudTransform(float dt)
	{
		if (m_humanoidFsm == null)
		{
			m_humanoidFsm = (roleEntityActor.animationData?.playerAnimationController)?.humanoidAnimationFsm?.Parameter;
			if (m_humanoidFsm == null)
			{
				return;
			}
		}
		float num = Mathf.DeltaAngle(0f, m_hudController.transform.localEulerAngles.x);
		float num2 = CalculateOffsetAngle();
		if (!Mathf.Approximately(num, num2))
		{
			float x = Mathf.SmoothDamp(num, num2, ref rotationVelocity, smoothTime);
			m_hudController.transform.localEulerAngles = new Vector3(x, 0f, 0f);
		}
	}

	private void UpdateHudVisibility(bool force = false)
	{
		if (m_cameraControllerComponent == null)
		{
			m_cameraControllerComponent = roleEntityActor.OwnerEntity.GetComponent<CameraControllerComponent, Game>();
			if (m_cameraControllerComponent == null)
			{
				return;
			}
		}
		bool flag = !Tickabled || m_isAim || m_cameraControllerComponent.CurrentRoleAlpha < 0.5f;
		if (flag == m_hudController.IsShow)
		{
			if (flag)
			{
				m_hudController.Hide();
			}
			else
			{
				m_hudController.Show(immediatley: true);
			}
		}
	}

	private float CalculateOffsetAngle()
	{
		Vector3 position = CameraUtil.GetWorldCameraPosition(World).ToUnityVector3();
		Vector3 vector = m_consultTrans.InverseTransformPoint(position);
		vector.x = 0f;
		float num = Vector3.Angle(Vector3.down, vector);
		float num2 = Mathf.Sign(Vector3.Cross(Vector3.down, vector).x);
		return Mathf.Clamp(num * num2, minOffsetAngle, maxOffsetAngle);
	}

	private void OnCameraFollowEntityChanged(uint cameraEntityId, uint roleEntityId)
	{
		ShowOrHidePlayerHud(roleEntityId, immediately: true);
	}

	private void PlayerChangeAimState(FAimStateChangeInfo aimStateChangeInfo)
	{
		if (m_isAim != aimStateChangeInfo.IsEnter)
		{
			m_isAim = aimStateChangeInfo.IsEnter;
			if (m_hasHud)
			{
				UpdateHudVisibility();
			}
		}
	}
}
