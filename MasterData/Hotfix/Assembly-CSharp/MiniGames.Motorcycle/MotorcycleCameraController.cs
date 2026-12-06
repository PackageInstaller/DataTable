using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Cinemachine;
using CommonFrameWork;
using UnityEngine;

namespace MiniGames.Motorcycle;

public class MotorcycleCameraController : MonoSingleton<MotorcycleCameraController>
{
	[CompilerGenerated]
	private sealed class PPCIAMIDGII : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public MotorcycleCameraController _003C_003E4__this;

		public float magnitude;

		public float duration;

		private Vector3 _003CoriginalPos_003E5__2;

		private float _003Celapsed_003E5__3;

		unsafe object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = *(short*)(nint)/*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Unknown opcode: 0xA9*/;
			}
		}

		unsafe object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = *(short*)(nint)/*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Unknown opcode: 0xA9*/;
			}
		}

		[DebuggerHidden]
		public PPCIAMIDGII(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			MotorcycleCameraController motorcycleCameraController = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				motorcycleCameraController.AHBFNCKLGBF = true;
				_003CoriginalPos_003E5__2 = motorcycleCameraController.transform.localPosition;
				_003Celapsed_003E5__3 = 0f;
				break;
			case 1:
				_003C_003E1__state = -1;
				break;
			}
			if (_003Celapsed_003E5__3 < duration)
			{
				float x = UnityEngine.Random.Range(-1f, 1f) * magnitude;
				float y = UnityEngine.Random.Range(-1f, 1f) * magnitude;
				motorcycleCameraController.transform.localPosition = _003CoriginalPos_003E5__2 + new Vector3(x, y, 0f);
				_003Celapsed_003E5__3 += Time.deltaTime;
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
			motorcycleCameraController.transform.localPosition = _003CoriginalPos_003E5__2;
			motorcycleCameraController.AHBFNCKLGBF = false;
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	public Camera mainCamera;

	public Transform cameraFollowNode;

	public CinemachineVirtualCamera mainVirtualCamera;

	public CinemachineVirtualCamera crashVirtualCamera;

	public CinemachineVirtualCamera debugVirtualCamera;

	public Player player;

	public Vector3 offset = new Vector3(0f, 5f, -10f);

	public Vector3 gazePointOffset = new Vector3(0f, 0f, 0f);

	public float turnAngleOffset = 1f;

	public float smoothTime = 0.3f;

	[Header("释放奥义偏移")]
	public float crashOffset = 1.5f;

	private float HODAOLDBKJK;

	[Header("减速偏移")]
	public float slowdownOffset = 1f;

	private float BEDGMJBNGGG;

	[Header("加速偏移")]
	public float accelerateOffset = -1f;

	private float KHOCPIHBGBN;

	private Vector3 EEFGLKHHLOA = Vector3.zero;

	private Vector3 LIAFFHFPPDO = Vector3.zero;

	private float EHDALOOCHHB;

	private bool KLLNMFKAAKK;

	private float JMFCJNMEONO;

	private Vector3 DONNONNLEHA;

	private Vector3 NKHELLEFAJF;

	private float FGMOFELDGCH;

	private float BLKAGNPENBJ = 1f;

	private bool JNLDFCBEGEA;

	private float HIGOCBKJJNM;

	private bool AHBFNCKLGBF;

	public void ECBLAMOCEIE(float MKLGCENPBKL, float KPFMABIPGCI)
	{
		if (!AHBFNCKLGBF)
		{
			StartCoroutine(FPPMBFIHCFF(MKLGCENPBKL, KPFMABIPGCI));
		}
	}

	private void LateUpdate()
	{
		if (player == null || MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.trackGeneration.ILJLENLMHEA)
		{
			return;
		}
		cameraFollowNode.localPosition = player.transform.position;
		if (KLLNMFKAAKK)
		{
			if (MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.curGameTime - JMFCJNMEONO >= EHDALOOCHHB)
			{
				CMHKILJFLEL();
			}
			return;
		}
		if (JNLDFCBEGEA)
		{
			float num = MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.curGameTime - HIGOCBKJJNM;
			LensSettings lens = mainVirtualCamera.m_Lens;
			if (num < BLKAGNPENBJ)
			{
				float t = num / BLKAGNPENBJ;
				mainVirtualCamera.transform.localPosition = Vector3.Lerp(mainVirtualCamera.transform.localPosition, DONNONNLEHA, t);
				mainVirtualCamera.transform.localRotation = Quaternion.Euler(Vector3.Lerp(mainVirtualCamera.transform.localPosition, NKHELLEFAJF, t));
				lens.FieldOfView = Mathf.Lerp(lens.FieldOfView, FGMOFELDGCH, t);
			}
			else
			{
				mainVirtualCamera.transform.localPosition = DONNONNLEHA;
				mainVirtualCamera.transform.localRotation = Quaternion.Euler(NKHELLEFAJF);
				lens.FieldOfView = FGMOFELDGCH;
			}
			mainVirtualCamera.m_Lens = lens;
			return;
		}
		Vector3 zero = Vector3.zero;
		float num2 = player.curSpeed - HODAOLDBKJK;
		if (num2 > 0f)
		{
			float num3 = Mathf.Clamp(num2 / (KHOCPIHBGBN - HODAOLDBKJK), 0f, 1f);
			zero = new Vector3(0f, 0f, num3 * accelerateOffset);
		}
		else
		{
			float num4 = Mathf.Clamp(num2 / (BEDGMJBNGGG - HODAOLDBKJK), 0f, 1f);
			zero = new Vector3(0f, 0f, num4 * slowdownOffset);
		}
		LIAFFHFPPDO = Vector3.SmoothDamp(LIAFFHFPPDO, zero, ref EEFGLKHHLOA, smoothTime);
		Vector3 localPosition = offset + LIAFFHFPPDO;
		mainVirtualCamera.transform.localPosition = localPosition;
		mainVirtualCamera.transform.LookAt(player.transform.position + gazePointOffset);
		float num5 = turnAngleOffset * (player.curTurnAngle / player.maxTurnAngle);
		mainVirtualCamera.transform.eulerAngles = new Vector3(mainVirtualCamera.transform.eulerAngles.x, 0f, mainVirtualCamera.transform.eulerAngles.z + num5);
	}

	public void OFIGMOEGCJC()
	{
		if (KLLNMFKAAKK)
		{
			CMHKILJFLEL();
		}
		JNLDFCBEGEA = true;
		HIGOCBKJJNM = MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.curGameTime;
	}

	public void GMEHEAONHFG()
	{
		debugVirtualCamera.gameObject.SetActive(!debugVirtualCamera.gameObject.activeSelf);
	}

	private void Update()
	{
		float num = 1f;
		float x = Mathf.Tan(mainVirtualCamera.m_Lens.FieldOfView * 0.5f * ((float)Math.PI / 180f)) * 2f * num * mainVirtualCamera.m_Lens.Aspect * 0.5f;
		mainVirtualCamera.transform.localScale = new Vector3(x, 1f, 1f);
	}

	public void AIADNMINANC()
	{
		crashVirtualCamera.gameObject.SetActive(value: true);
		JMFCJNMEONO = MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.curGameTime;
		KLLNMFKAAKK = true;
	}

	[IteratorStateMachine(typeof(PPCIAMIDGII))]
	private IEnumerator FPPMBFIHCFF(float MKLGCENPBKL, float KPFMABIPGCI)
	{
		//yield-return decompiler failed: Could not find currentField
		return new PPCIAMIDGII(0)
		{
			_003C_003E4__this = this,
			duration = MKLGCENPBKL,
			magnitude = KPFMABIPGCI
		};
	}

	public void FDKIFBOMNDA()
	{
	}

	public override void Awake()
	{
		base.Awake();
		mainCamera.tag = "MainCamera";
	}

	public void CMHKILJFLEL()
	{
		crashVirtualCamera.gameObject.SetActive(value: false);
		KLLNMFKAAKK = false;
	}

	public void FAGHHFMMNLH(Player FOKCCMBPPMC)
	{
		player = FOKCCMBPPMC;
		PFGEECIGOMK dataById = LKPKEOCIFAI.ODMFBACCLND.GetDataById(FOKCCMBPPMC.gunData.LLCBOJAONAO);
		if (dataById != null)
		{
			if (dataById.ANHAHNCDPAF.Count >= 3)
			{
				DONNONNLEHA = new Vector3((float)dataById.ANHAHNCDPAF[0], (float)dataById.ANHAHNCDPAF[1], (float)dataById.ANHAHNCDPAF[2]);
			}
			if (dataById.GOJJGFMBOFP.Count >= 3)
			{
				NKHELLEFAJF = new Vector3((float)dataById.GOJJGFMBOFP[0], (float)dataById.GOJJGFMBOFP[1], (float)dataById.GOJJGFMBOFP[2]);
			}
			FGMOFELDGCH = dataById.DCPFNLNEDKE;
			if (dataById.JAOPBLPKICI.Count >= 3)
			{
				crashVirtualCamera.transform.localPosition = new Vector3((float)dataById.JAOPBLPKICI[0], (float)dataById.JAOPBLPKICI[1], (float)dataById.JAOPBLPKICI[2]);
			}
			if (dataById.FGHNFLDJLMB.Count >= 3)
			{
				Vector3 euler = new Vector3((float)dataById.FGHNFLDJLMB[0], (float)dataById.FGHNFLDJLMB[1], (float)dataById.FGHNFLDJLMB[2]);
				crashVirtualCamera.transform.localRotation = Quaternion.Euler(euler);
			}
			LensSettings lens = crashVirtualCamera.m_Lens;
			lens.FieldOfView = dataById.GMNKONCKDPA;
			crashVirtualCamera.m_Lens = lens;
			EHDALOOCHHB = (float)dataById.DOBDLBEIHCF * 0.001f;
		}
		HODAOLDBKJK = FOKCCMBPPMC.minNormalSpeed;
		BEDGMJBNGGG = 0f;
		KHOCPIHBGBN = FOKCCMBPPMC.normalSpeed;
		mainVirtualCamera.gameObject.SetActive(value: true);
		crashVirtualCamera.gameObject.SetActive(value: false);
		debugVirtualCamera.gameObject.SetActive(value: false);
	}
}
