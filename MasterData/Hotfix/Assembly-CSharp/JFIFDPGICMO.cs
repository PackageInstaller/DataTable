using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public sealed class JFIFDPGICMO : HLFJFFGAHIC
{
	private struct HANJKBKLALB
	{
		private readonly SkinnedMeshRenderer MFKFOFGANOO;

		private readonly Transform[] DHLIHBGHIBK;

		private readonly Transform JAIKGLBMJNE;

		public void KCCFLHAEGFG()
		{
			if (!(MFKFOFGANOO == null))
			{
				MFKFOFGANOO.bones = DHLIHBGHIBK;
				MFKFOFGANOO.rootBone = JAIKGLBMJNE;
			}
		}

		public HANJKBKLALB(SkinnedMeshRenderer PIKMELFJMGI, Transform[] MNDEJEILIJC)
		{
			MFKFOFGANOO = PIKMELFJMGI;
			DHLIHBGHIBK = MNDEJEILIJC;
			JAIKGLBMJNE = PIKMELFJMGI.rootBone;
		}
	}

	private struct HDEKGODMIBH(Transform NMHIDLMLBHE)
	{
		private readonly Transform DBJOIDADKOE = NMHIDLMLBHE;

		private readonly Transform FCCAIMEGIKH = NMHIDLMLBHE.parent;

		private readonly Vector3 NOKKGPADENC = NMHIDLMLBHE.localPosition;

		private readonly Quaternion DCJKBPCJHNE = NMHIDLMLBHE.localRotation;

		private readonly Vector3 OHCLPPIHFBE = NMHIDLMLBHE.localScale;

		private readonly int OBBICPDEHIK = NMHIDLMLBHE.gameObject.layer;

		private readonly bool APIGPEMABDD = NMHIDLMLBHE.gameObject.activeSelf;

		public void KCCFLHAEGFG()
		{
			if (!(DBJOIDADKOE == null))
			{
				DBJOIDADKOE.SetParent(FCCAIMEGIKH, worldPositionStays: false);
				DBJOIDADKOE.localPosition = NOKKGPADENC;
				DBJOIDADKOE.localRotation = DCJKBPCJHNE;
				DBJOIDADKOE.localScale = OHCLPPIHFBE;
				DBJOIDADKOE.gameObject.layer = OBBICPDEHIK;
				DBJOIDADKOE.gameObject.SetActive(APIGPEMABDD);
			}
		}
	}

	[CompilerGenerated]
	private sealed class MBKMADHNDNJ
	{
		public JFIFDPGICMO _003C_003E4__this;

		public int version;

		public Action<bool> onReady;

		public MBKMADHNDNJ()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal void PEBOFPJKHGO()
		{
			_003C_003E4__this.EPGHDEGDGGP(version, onReady);
		}
	}

	private int NDLBEKKJDKM;

	private bool IEDNIEJIBFG;

	private bool EFBCNMOFMHF;

	private GameObject MONENDGMJAO;

	private LODCustomGroup IGNFEFNGBGF;

	private bool COHINLFDKOM;

	private bool AIANOLIGPBH;

	private TransformConstraint NNOFBJHHCHD;

	private readonly List<HDEKGODMIBH> HCAMIBILGNO = new List<HDEKGODMIBH>();

	private readonly List<HANJKBKLALB> HFNGFKLDCCL = new List<HANJKBKLALB>();

	private readonly Dictionary<Renderer, bool> GOMOKEJAHOF = new Dictionary<Renderer, bool>();

	private readonly Dictionary<TransformConstraint, bool> KOOKJBEACOK = new Dictionary<TransformConstraint, bool>();

	private void GIMHALNCDNL(Transform NMHIDLMLBHE)
	{
		TransformConstraint[] components = NMHIDLMLBHE.GetComponents<TransformConstraint>();
		foreach (TransformConstraint transformConstraint in components)
		{
			KOOKJBEACOK.Add(transformConstraint, transformConstraint.enabled);
			transformConstraint.enabled = false;
		}
	}

	private void EPGHDEGDGGP(int CIKJEHLNBCI, Action<bool> FLHJDGIHEFM)
	{
		if (CIKJEHLNBCI != NDLBEKKJDKM)
		{
			return;
		}
		EFBCNMOFMHF = false;
		if (IEDNIEJIBFG)
		{
			BACGNJEFFDB();
			return;
		}
		try
		{
			if (MONENDGMJAO == null || ENIBDIEHGGO == null || !HKIAHPPIIPP)
			{
				FLHJDGIHEFM?.Invoke(obj: false);
				return;
			}
			IGNFEFNGBGF.FCPBGGKCBJF(0, EEHMCOEDBDI: false, COCPLDFPOOD: true);
			bool flag = false;
			Renderer[] componentsInChildren = ENIBDIEHGGO.GetComponentsInChildren<Renderer>(includeInactive: true);
			foreach (Renderer renderer in componentsInChildren)
			{
				if (renderer is SkinnedMeshRenderer skinnedMeshRenderer)
				{
					flag |= skinnedMeshRenderer.sharedMesh != null;
				}
				else if (renderer is MeshRenderer)
				{
					flag |= renderer.GetComponent<MeshFilter>()?.sharedMesh != null;
				}
			}
			FLHJDGIHEFM?.Invoke(flag);
		}
		catch (Exception arg)
		{
			ICGIBJMKKJL.HCACLDKOOCC($"[DarKovSkill] Temporary weapon mesh binding failed, path={BEDLNMOFOIA}, error={arg}");
			FLHJDGIHEFM?.Invoke(obj: false);
		}
	}

	protected override void CPEILANIBLM(GameObject LLJMDMEOLKJ)
	{
	}

	public JFIFDPGICMO(KLEJAKJNEKA PNAGOABKCNC)
		: base(PNAGOABKCNC)
	{
	}

	private static Transform PKILGGBKNCI(Transform IIHMKDNGOAA, Transform PKPBGIGGAOF, Transform AJLOLMHNIPN)
	{
		if (AJLOLMHNIPN == null)
		{
			return null;
		}
		if (AJLOLMHNIPN == IIHMKDNGOAA)
		{
			return PKPBGIGGAOF;
		}
		if (!AJLOLMHNIPN.IsChildOf(IIHMKDNGOAA))
		{
			return AJLOLMHNIPN;
		}
		string n = MMJCJHGDHGJ.EAHJEPCJOJJ(IIHMKDNGOAA, AJLOLMHNIPN);
		return PKPBGIGGAOF.Find(n) ?? AJLOLMHNIPN;
	}

	protected override void MHEEICBDOEE()
	{
		NDLBEKKJDKM++;
		CIJLKJIPDDJ();
	}

	public void ACOFDDBLBMI()
	{
		IEDNIEJIBFG = true;
		FPNPPHIPMGF(HAMJCPFIONN: false);
		if (!EFBCNMOFMHF)
		{
			BACGNJEFFDB();
		}
	}

	public bool MCFCIMDABED(GameObject EKLBBIIKNGM, Action<bool> FLHJDGIHEFM = null)
	{
		MBKMADHNDNJ CS_0024_003C_003E8__locals6 = new MBKMADHNDNJ();
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		CS_0024_003C_003E8__locals6.onReady = FLHJDGIHEFM;
		if (IEDNIEJIBFG || !HKIAHPPIIPP || ENIBDIEHGGO == null || EKLBBIIKNGM == null || MONENDGMJAO != null)
		{
			return false;
		}
		Transform transform = ENIBDIEHGGO.transform;
		Transform transform2 = EKLBBIIKNGM.transform;
		Transform transform3 = transform.Find("Weapon");
		Transform transform4 = transform2.Find("Weapon");
		if (transform3 == null || transform4 == null)
		{
			return false;
		}
		MONENDGMJAO = EKLBBIIKNGM;
		Transform[] componentsInChildren = transform.GetComponentsInChildren<Transform>(includeInactive: true);
		foreach (Transform nMHIDLMLBHE in componentsInChildren)
		{
			HCAMIBILGNO.Add(new HDEKGODMIBH(nMHIDLMLBHE));
		}
		Renderer[] componentsInChildren2 = transform.GetComponentsInChildren<Renderer>(includeInactive: true);
		foreach (Renderer renderer in componentsInChildren2)
		{
			GOMOKEJAHOF.Add(renderer, renderer.enabled);
		}
		SkinnedMeshRenderer[] componentsInChildren3 = transform.GetComponentsInChildren<SkinnedMeshRenderer>(includeInactive: true);
		foreach (SkinnedMeshRenderer skinnedMeshRenderer in componentsInChildren3)
		{
			Transform[] bones = skinnedMeshRenderer.bones;
			HFNGFKLDCCL.Add(new HANJKBKLALB(skinnedMeshRenderer, bones));
			Transform[] array = new Transform[bones.Length];
			for (int j = 0; j < bones.Length; j++)
			{
				array[j] = PKILGGBKNCI(transform, transform2, bones[j]);
			}
			skinnedMeshRenderer.bones = array;
			skinnedMeshRenderer.rootBone = PKILGGBKNCI(transform, transform2, skinnedMeshRenderer.rootBone);
		}
		transform.SetParent(transform2, worldPositionStays: false);
		transform.localPosition = Vector3.zero;
		transform.localRotation = Quaternion.identity;
		transform.localScale = Vector3.one;
		OCPKOJOMJJE.IBHLNCGFODE(ENIBDIEHGGO, EKLBBIIKNGM.layer, DEGIKJNDPNE: true);
		GIMHALNCDNL(transform);
		GIMHALNCDNL(transform3);
		Quaternion quaternion = Quaternion.Inverse(transform3.localRotation);
		NNOFBJHHCHD = transform.gameObject.AddComponent<TransformConstraint>();
		NNOFBJHHCHD.source = transform4;
		NNOFBJHHCHD.JEMOFFGIFJH(quaternion * -transform3.localPosition, quaternion.eulerAngles);
		NNOFBJHHCHD.MILBOIPPMKP();
		IGNFEFNGBGF = ENIBDIEHGGO.GetComponent<LODCustomGroup>();
		COHINLFDKOM = IGNFEFNGBGF == null;
		if (COHINLFDKOM)
		{
			IGNFEFNGBGF = ENIBDIEHGGO.AddComponent<LODCustomGroup>();
		}
		AIANOLIGPBH = IGNFEFNGBGF.enabled;
		IGNFEFNGBGF.enabled = true;
		IGNFEFNGBGF.MLMEEEDKBPA(DEGIKJNDPNE: true);
		EFBCNMOFMHF = true;
		CS_0024_003C_003E8__locals6.version = NDLBEKKJDKM;
		try
		{
			IGNFEFNGBGF.FMIGCLBEFLP(0, BOGLNCMNGGG: false, EEDDFJCHJJD: false, () =>
			{
				CS_0024_003C_003E8__locals6._003C_003E4__this.EPGHDEGDGGP(CS_0024_003C_003E8__locals6.version, CS_0024_003C_003E8__locals6.onReady);
			});
		}
		catch
		{
			EFBCNMOFMHF = false;
			throw;
		}
		return true;
	}

	private void CIJLKJIPDDJ()
	{
		IEDNIEJIBFG = true;
		if (NNOFBJHHCHD != null)
		{
			NNOFBJHHCHD.enabled = false;
			NNOFBJHHCHD.source = null;
			UnityEngine.Object.Destroy(NNOFBJHHCHD);
			NNOFBJHHCHD = null;
		}
		if (IGNFEFNGBGF != null)
		{
			IGNFEFNGBGF.GCOIBHGFMOC();
			IGNFEFNGBGF.enabled = AIANOLIGPBH;
			if (COHINLFDKOM)
			{
				IGNFEFNGBGF.enabled = false;
			}
			IGNFEFNGBGF = null;
		}
		foreach (HANJKBKLALB item in HFNGFKLDCCL)
		{
			item.KCCFLHAEGFG();
		}
		HFNGFKLDCCL.Clear();
		foreach (KeyValuePair<Renderer, bool> item2 in GOMOKEJAHOF)
		{
			if (item2.Key != null)
			{
				item2.Key.enabled = item2.Value;
			}
		}
		GOMOKEJAHOF.Clear();
		foreach (HDEKGODMIBH item3 in HCAMIBILGNO)
		{
			item3.KCCFLHAEGFG();
		}
		HCAMIBILGNO.Clear();
		foreach (KeyValuePair<TransformConstraint, bool> item4 in KOOKJBEACOK)
		{
			if (item4.Key != null)
			{
				item4.Key.enabled = item4.Value;
			}
		}
		KOOKJBEACOK.Clear();
		MONENDGMJAO = null;
	}
}
