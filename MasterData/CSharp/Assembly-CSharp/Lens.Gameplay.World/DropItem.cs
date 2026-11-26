using System;
using AK.Wwise;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.World.DropItems;
using Lens.Framework.Utility;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.World;

public class DropItem : MonoBehaviour
{
	private const string AUDIO_DEFAULT_VALUE = "Play_SFX_System_UI_Team_Seat_Click";

	private static RaycastHit[] m_raycastHit;

	public float gravity;

	[Header("额外高度")]
	public float extraHeight;

	[Header("溅射次数")]
	public int boomTimes = 1;

	private int m_LeftBoomTimes;

	[Header("溅射衰减")]
	public float boomAttenuation = 0.5f;

	[Header("溅射速度")]
	public int minStartSpeed;

	public int maxStartSpeed;

	[Header("溅射角度")]
	public int minElevationAngle;

	public int maxElevationAngle;

	[Header("跟随参数")]
	public float followTime = 0.5f;

	public bool scaleChange;

	[Header("碰撞检测层")]
	public LayerMask groundMask;

	public float delayTimeAfterHit = 0.5f;

	[Header("浮空")]
	public float floatingHeight = 1f;

	public float floatingDuration = 2f;

	[HideInInspector]
	public float origDuration;

	public Animation floatBeginAnim;

	[Header("呼吸（浮空状态下）")]
	public AnimationCurve breathCurve;

	public GameObject goLoop;

	[Header("特效")]
	public GameObject effectAppear;

	public GameObject effectCollect;

	public string flyOut = "Play_SFX_System_UI_Team_Seat_Click";

	public string hitGround = "Play_SFX_System_UI_Team_Seat_Click";

	public string flyStart = "Play_SFX_System_UI_Team_Seat_Click";

	public string hitPlayer = "Play_SFX_System_UI_Team_Seat_Click";

	public Action onSelectFlyOutAudio;

	public Action onSelectHitGroundAudio;

	public Action onSelectFlyStartAudio;

	public Action onSelectAttachAudio;

	[Header("内嵌图标(水晶用)")]
	public Renderer billboardRender;

	private Vector3 velocity = Vector3.zero;

	private Vector3 GritySpeed = Vector3.zero;

	private int bounceSpeed = 5;

	private float curJumpSpeed;

	private Vector3 m_boomSpeed = Vector3.zero;

	private float defaultStartSpeed;

	private float dTime;

	private float afterHitTime;

	private bool isFirstCollision;

	private int curElevationAngle;

	private float curRotateAngle;

	private float dynamicFollowtime;

	private Action<DropItemData> collection;

	private UnityAction collectionLua;

	private Action<GameObject> m_recycle;

	private Action<EDropStep> m_stepAction;

	private bool m_isHitGround;

	private Vector3 m_groundPosition;

	private EDropStep m_curStep;

	private float m_floatingTime;

	private float m_collectTime;

	private DropItemData m_DropItemData;

	private Material _billboardMaterial;

	private static readonly int MainTex = Shader.PropertyToID("_MainTex");

	private Transform replaceLoopTrans;

	private float m_scaleTimer;

	public float m_duration = 0.4f;

	private float m_scale1 = 1f;

	private float m_scale2 = 1.25f;

	private float m_scale3 = 0.75f;

	public bool noFollow;

	private bool m_FollowLock;

	private Action m_OnFloatTimeOverOverride;

	public EDropItemPoolEnum dropItemType
	{
		get
		{
			if (m_DropItemData == null)
			{
				return EDropItemPoolEnum.Normal;
			}
			return m_DropItemData.dropItemType;
		}
	}

	public Action onItemReleased { get; set; }

	public bool cacheFlag { get; set; }

	private void SelectFlyOutAudio()
	{
		onSelectFlyOutAudio?.Invoke();
	}

	private void SetFlyOutNull()
	{
		flyOut = null;
	}

	private void SelectHitGroundAudio()
	{
		onSelectHitGroundAudio?.Invoke();
	}

	private void SetHitGroundNull()
	{
		hitGround = null;
	}

	private void SelectStartAudio()
	{
		onSelectFlyStartAudio?.Invoke();
	}

	private void SetStartNull()
	{
		flyStart = null;
	}

	private void SelectAttachAudio()
	{
		onSelectAttachAudio?.Invoke();
	}

	private void SetAttachNull()
	{
		hitPlayer = null;
	}

	public void LockFollow(Action onFloatTimeOverOverride)
	{
		m_FollowLock = true;
		m_OnFloatTimeOverOverride = onFloatTimeOverOverride;
	}

	public void UnLockFollow()
	{
		m_OnFloatTimeOverOverride = null;
		m_FollowLock = false;
	}

	public virtual void Reset2Cache()
	{
		m_FollowLock = false;
		m_OnFloatTimeOverOverride = null;
		if (onItemReleased != null)
		{
			onItemReleased();
			onItemReleased = null;
		}
	}

	public void ResetGoLoop()
	{
		goLoop.SetActive(value: true);
		goLoop.transform.localScale = Vector3.one;
	}

	private void Awake()
	{
		origDuration = floatingDuration;
	}

	private void OnDestroy()
	{
		if (billboardRender != null)
		{
			billboardRender.MaterialDestroy();
		}
		m_OnFloatTimeOverOverride = null;
		if (onItemReleased != null)
		{
			onItemReleased();
			onItemReleased = null;
		}
	}

	private void ChangeState(EDropStep state)
	{
		m_curStep = state;
		m_stepAction?.Invoke(m_curStep);
	}

	public void SetDropItemDataForLua(float height, float time, Vector3 bornPosition, float randomRotateAngle, UnityAction collectCallback, Action<GameObject> recycle)
	{
		collectionLua = collectCallback;
		CommonSetDropItemData(height, time, bornPosition, randomRotateAngle, recycle);
	}

	public void SetDropItemData(float height, float time, Vector3 bornPosition, float randomRotateAngle, Action<DropItemData> collectCallback, Action<GameObject> recycle, DropItemData dropItemData = null, Action<EDropStep> stepAction = null)
	{
		collection = collectCallback;
		m_stepAction = stepAction;
		CommonSetDropItemData(height, time, bornPosition, randomRotateAngle, recycle, dropItemData);
	}

	public void SetIcon(string iconPath)
	{
		if (string.IsNullOrEmpty(iconPath))
		{
			billboardRender.gameObject.SetActive(value: false);
			return;
		}
		if (_billboardMaterial == null)
		{
			_billboardMaterial = billboardRender.MaterialGet("DropItem");
		}
		LuaUtility.LoadTexture(iconPath, (Texture tex) =>
		{
			_billboardMaterial.SetTexture(MainTex, tex);
		});
		billboardRender.gameObject.SetActive(value: true);
	}

	private void CommonSetDropItemData(float height, float time, Vector3 bornPosition, float randomRotateAngle, Action<GameObject> recycle, DropItemData dropItemData = null)
	{
		if (m_raycastHit == null)
		{
			m_raycastHit = new RaycastHit[1];
		}
		m_recycle = recycle;
		m_DropItemData = dropItemData;
		int num = UnityEngine.Random.Range(minStartSpeed, maxStartSpeed);
		curElevationAngle = UnityEngine.Random.Range(minElevationAngle, maxElevationAngle);
		curRotateAngle = randomRotateAngle;
		m_boomSpeed = Quaternion.Euler(new Vector3(0f, curRotateAngle, curElevationAngle)) * Vector3.right * num;
		m_groundPosition = bornPosition;
		transform.position = new Vector3(bornPosition.x, bornPosition.y + height + extraHeight, bornPosition.z);
		m_LeftBoomTimes = boomTimes;
		afterHitTime = 0f;
		dTime = 0f;
		dynamicFollowtime = followTime;
		isFirstCollision = false;
		m_isHitGround = false;
		ChangeState(EDropStep.Boom);
		m_floatingTime = 0f;
		m_scaleTimer = 0f;
		replaceLoopTrans = transform.Find("replaceLoop");
		bool flag = replaceLoopTrans != null;
		int num2 = ((!flag) ? 1 : 2);
		if (goLoop != null)
		{
			goLoop.transform.localScale = new Vector3(num2, num2, num2);
			goLoop.SetActive(!flag);
		}
		if (effectAppear != null)
		{
			effectAppear.transform.localScale = new Vector3(num2, num2, num2);
			effectAppear.SetActive(value: false);
		}
		if (effectCollect != null)
		{
			effectCollect.transform.localScale = new Vector3(num2, num2, num2);
			effectCollect.SetActive(value: false);
		}
		if ((bool)floatBeginAnim)
		{
			floatBeginAnim.Play("anim_begin_idle");
		}
		AudioManager.Play(flyOut, gameObject);
	}

	private void FixedUpdate()
	{
		switch (m_curStep)
		{
		case EDropStep.Boom:
			SimBoom();
			break;
		case EDropStep.Floating:
			Floating();
			break;
		case EDropStep.Follow:
			FollowTarget();
			break;
		case EDropStep.Recycle:
			WaitRecycle();
			break;
		}
	}

	private void SimBoom()
	{
		GritySpeed.y = gravity * (dTime += Time.fixedDeltaTime) * 2f;
		Vector3 vector = (m_isHitGround ? m_boomSpeed : (m_boomSpeed + GritySpeed));
		transform.position += vector * Time.fixedDeltaTime;
		if (replaceLoopTrans != null)
		{
			m_scaleTimer += Time.fixedDeltaTime;
			if (m_scaleTimer < m_duration / 2f)
			{
				float t = m_scaleTimer / (m_duration / 2f);
				float num = Mathf.Lerp(m_scale1, m_scale2, t);
				replaceLoopTrans.localScale = new Vector3(num, num, num);
			}
			else
			{
				float t2 = (m_scaleTimer - m_duration / 2f) / (m_duration / 2f);
				float num2 = Mathf.Lerp(m_scale2, m_scale3, t2);
				replaceLoopTrans.localScale = new Vector3(num2, num2, num2);
			}
		}
		SimNoBounce(vector);
	}

	private void SimByBounce(Vector3 boomVelocity)
	{
		if (!m_isHitGround)
		{
			if (boomVelocity.y < 0f)
			{
				Ray ray = new Ray(transform.position, Vector3.down);
				if (Physics.RaycastNonAlloc(ray.origin, ray.direction, m_raycastHit, floatingHeight, groundMask, QueryTriggerInteraction.Ignore) > 0)
				{
					m_groundPosition = m_raycastHit[0].point;
					m_boomSpeed = Quaternion.Euler(new Vector3(0f, curRotateAngle, curElevationAngle)) * Vector3.right * bounceSpeed;
					m_isHitGround = true;
				}
			}
		}
		else
		{
			float y = m_groundPosition.y;
			if (transform.position.y >= y)
			{
				Vector3 position = transform.position;
				position.y = y;
				transform.position = position;
				ChangeState(EDropStep.Floating);
				m_floatingTime = 0f;
			}
		}
	}

	private void SimNoBounce(Vector3 boomVelocity)
	{
		if (!(boomVelocity.y < 0f))
		{
			return;
		}
		float y = m_groundPosition.y;
		if (!(transform.position.y <= y))
		{
			return;
		}
		Vector3 position = transform.position;
		position.y = y;
		transform.position = position;
		m_LeftBoomTimes--;
		if (m_LeftBoomTimes == 0)
		{
			ChangeState(EDropStep.Floating);
			if ((bool)floatBeginAnim)
			{
				floatBeginAnim.Play("anim_begin_floating");
			}
			if (effectAppear != null)
			{
				effectAppear.SetActive(value: true);
			}
			m_floatingTime = 0f;
			if (replaceLoopTrans != null)
			{
				replaceLoopTrans.localScale = new Vector3(m_scale3, m_scale3, m_scale3);
			}
		}
		else
		{
			m_boomSpeed *= boomAttenuation;
			m_floatingTime = 0f;
			dTime = 0f;
			m_scaleTimer = 0f;
		}
		AudioManager.Play(hitGround, gameObject);
	}

	private void Floating()
	{
		if (m_floatingTime > floatingDuration)
		{
			if (m_FollowLock)
			{
				if (m_OnFloatTimeOverOverride != null)
				{
					m_OnFloatTimeOverOverride();
					m_OnFloatTimeOverOverride = null;
				}
			}
			else
			{
				if (effectAppear != null)
				{
					effectAppear.SetActive(value: false);
				}
				AudioManager.Play(flyStart, gameObject);
				ChangeState(EDropStep.Follow);
			}
		}
		m_floatingTime += Time.fixedDeltaTime;
		float num = breathCurve.Evaluate(m_floatingTime);
		Vector3 position = transform.position;
		position.y = m_groundPosition.y + num;
		transform.position = position;
	}

	private void FollowTarget()
	{
		dynamicFollowtime = Math.Max(dynamicFollowtime - Time.fixedDeltaTime / 2f, 0f);
		if (scaleChange && goLoop != null)
		{
			goLoop.transform.localScale = dynamicFollowtime / followTime * Vector3.one;
		}
		if (noFollow)
		{
			if (dynamicFollowtime / followTime < 0.05f)
			{
				DropEnd();
			}
			return;
		}
		EntityHandle controllingHeroEntity = EntityManager.ControllingHeroEntity;
		if (controllingHeroEntity == null)
		{
			return;
		}
		AliveEntity entity = controllingHeroEntity.GetEntity<AliveEntity>();
		if (entity == null || entity.model == null)
		{
			return;
		}
		Transform transform = entity.model.GetTransform("HitPoint");
		if (!(transform == null))
		{
			Vector3 position = transform.position;
			base.transform.position = Vector3.SmoothDamp(base.transform.position, position, ref velocity, dynamicFollowtime);
			if (Vector3.SqrMagnitude(base.transform.position - position) <= 0.01f)
			{
				DropEnd();
			}
		}
	}

	private void DropEnd()
	{
		AudioManager.Play(hitPlayer, gameObject);
		collection?.Invoke(m_DropItemData);
		collectionLua?.Invoke();
		if (goLoop != null)
		{
			goLoop.SetActive(value: false);
		}
		if (replaceLoopTrans != null)
		{
			UnityEngine.Object.Destroy(replaceLoopTrans.gameObject);
		}
		if (effectCollect != null)
		{
			ChangeState(EDropStep.Recycle);
			effectCollect.SetActive(value: true);
			m_collectTime = Time.time;
		}
		else
		{
			ChangeState(EDropStep.None);
			m_recycle?.Invoke(gameObject);
		}
	}

	private void WaitRecycle()
	{
		if (Time.time - m_collectTime > 0.5f)
		{
			ChangeState(EDropStep.None);
			m_recycle?.Invoke(gameObject);
			m_stepAction = null;
		}
	}
}
