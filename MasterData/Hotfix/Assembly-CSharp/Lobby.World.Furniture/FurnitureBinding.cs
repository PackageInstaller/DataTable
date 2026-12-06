using System.Runtime.CompilerServices;
using CommonFrameWork;
using LogEngine;
using UnityEngine;

namespace Lobby.World.Furniture;

[DisallowMultipleComponent]
public class FurnitureBinding : CoverArtCtrl
{
	public uint roomId;

	public uint furnitureId;

	public bool isDynamic;

	public KOALNCOOKKG FurnitureEntity;

	[CompilerGenerated]
	private KCOENLLBIBO IIMNLDLGNOG__BackingField;

	public DKIJFADNHCH loadingLayer;

	public Animator animator;

	private float JJCHAGDPGCP = 0.2f;

	private float BBCDHCEFKJK = -0.3f;

	private bool JJIPIHLBHHK;

	internal KCOENLLBIBO FHEBDBDKJIF
	{
		[CompilerGenerated]
		get
		{
			return IIMNLDLGNOG__BackingField;
		}
		[CompilerGenerated]
		set
		{
			IIMNLDLGNOG__BackingField = value;
		}
	}

	private void OnTriggerExit(Collider FAGMGGJEEDO)
	{
		if (furnitureId == 10602 && FAGMGGJEEDO.gameObject.CompareTag("Player") && animator != null)
		{
			JJIPIHLBHHK = false;
		}
	}

	public void OEOKGCNADEJ(KOALNCOOKKG DKCCIKDMMLJ)
	{
		roomId = DKCCIKDMMLJ.FGGOFDJBDKM;
		furnitureId = DKCCIKDMMLJ.FCPGFIFHLFO;
		isDynamic = DKCCIKDMMLJ.NNDKKKIIBOH;
		FurnitureEntity = DKCCIKDMMLJ;
		gameObject.name = $"{gameObject.name}_{furnitureId}";
		NFGCDCPKKGJ();
	}

	public void JLEHICNDCCM()
	{
		FurnitureEntity?.MHEEICBDOEE();
	}

	private void NFGCDCPKKGJ()
	{
		if (furnitureId == 10602 && animator != null)
		{
			animator.speed = 0f;
		}
	}

	private void OnEnable()
	{
		if (FurnitureEntity?.NGDDIIBGNLA == this)
		{
			FurnitureEntity.OGIMELBPMAF();
		}
	}

	public void DAEMAIHIPAL(uint FGGOFDJBDKM, uint FCPGFIFHLFO, bool NNDKKKIIBOH, PJOLOJOBHBJ FGBBNAOCOJJ = null)
	{
		roomId = FGGOFDJBDKM;
		furnitureId = FCPGFIFHLFO;
		LogicArtConnectID = (int)FCPGFIFHLFO;
		isDynamic = NNDKKKIIBOH;
		if (FCPGFIFHLFO != 0 && !(MonoSingleton<LobbyHelper>.IMEHFOJFKKB == null) && MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr != null)
		{
			if (FGBBNAOCOJJ == null && MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.IEIAFCGFBHG(FCPGFIFHLFO) != null)
			{
				LoggerHelper.Error($"有相同FurnitureId家具创建！furnitureId：{FCPGFIFHLFO}   name:{gameObject.name}");
			}
			if (LKPKEOCIFAI.AKFPNKIJMND.GetDataById(FCPGFIFHLFO) == null)
			{
				LoggerHelper.Error($"lobbyFurnitureData is null.   furnitureId:{FCPGFIFHLFO}   name:{gameObject.name}");
				return;
			}
			FurnitureEntity = new KOALNCOOKKG();
			FurnitureEntity.LPGHBBNLIFA(this, NNDKKKIIBOH, FGBBNAOCOJJ);
			gameObject.name = $"{gameObject.name}_{FCPGFIFHLFO}";
			NFGCDCPKKGJ();
		}
	}

	private void OnTriggerStay(Collider FAGMGGJEEDO)
	{
		if (furnitureId == 10602 && FAGMGGJEEDO.gameObject.CompareTag("Player") && animator != null)
		{
			if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.LFDIPBEFEPP != null && MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.LFDIPBEFEPP.IFAEGHIGJOI())
			{
				JJIPIHLBHHK = true;
			}
			else
			{
				JJIPIHLBHHK = false;
			}
		}
	}

	private void Awake()
	{
		animator = GetComponent<Animator>();
	}

	private void OnDisable()
	{
		JFIJHGMFIDH.IMEHFOJFKKB?.LFIGHMEGAKD(gameObject);
	}

	private void Update()
	{
		if (furnitureId == 10602 && animator != null)
		{
			if (JJIPIHLBHHK && MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.NFPCBJLKFBL)
			{
				float a = animator.speed + JJCHAGDPGCP * Time.deltaTime;
				animator.speed = Mathf.Min(a, 1f);
			}
			else
			{
				float a2 = animator.speed + BBCDHCEFKJK * Time.deltaTime;
				animator.speed = Mathf.Max(a2, 0f);
			}
		}
	}

	public void MHEEICBDOEE()
	{
		JFIJHGMFIDH.IMEHFOJFKKB?.LFIGHMEGAKD(gameObject);
		if (isDynamic)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(gameObject);
		}
	}
}
