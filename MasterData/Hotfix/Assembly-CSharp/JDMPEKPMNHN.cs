using System;
using GF.DarKov;
using UnityEngine;

public class JDMPEKPMNHN : BOKNLBMHDEO, JCMIIHNGEBA, MLOCLDHOPAO
{
	private const string MLKBPDHEJKC = "PlayerCharacterShadowRuntime";

	private const string HADDAMPAMMJ = "PlayerCharacterShadow_Target";

	private const string IEBMEBKKCAP = "PlayerCharacterShadow_Direction";

	private const float EKDNFBDICOL = 0.0001f;

	private static readonly Vector3 IANJBALJCNC = new Vector3(-0.35f, -1f, -0.35f).normalized;

	private Transform GDLEOKDBOJD;

	private GameObject LEILNCNJPHN;

	private Transform FAMPAONEHMP;

	private Transform PNAFBEGGKLB;

	private PlayerCharacterShadowController LBMHMAJPAPD;

	private Vector3 FNPENBDGLOA = IANJBALJCNC;

	private Vector3 FCPAAEOOLIN;

	private bool HKKAOMABIBN;

	private bool DMIJKNAGMMB;

	private bool OOOGDMDCEAK;

	private bool FIDJNKCMCPJ;

	private bool PDLJMEJHCEL;

	private bool IIJJPFBMOGK;

	private LIAIHHNALDJ OFJGIIDKCKB;

	private NLCBCOBAPED BHJJDODKCIF;

	private Transform NLBDAOIGHNN;

	private Transform KOLOLLENLFO;

	private Transform CLDEIMLFONH;

	private Vector3 NAIEGHFGDPD;

	private Vector3 EGIJDAHFKHN;

	private float BFPMKJMAHEF;

	private bool HEPCGCLLACJ;

	private LayerMask NIJCNGDCNAH;

	private void OCKJDBOIDCM(Vector3 AIKBEILBMJH, Vector3 KJFHGALPJLK)
	{
		PJOGGEJNJEP.FFEPGIOEGFJ(LBMHMAJPAPD);
		float num = Mathf.Clamp01(LBMHMAJPAPD.AAOKNCBCKDF);
		bool flag = LBMHMAJPAPD.enableLocalBrightness && (LBMHMAJPAPD.FOPMHGIFDLM || num > 0.0001f);
		float num2 = (flag ? num : 0f);
		Vector3 vector = Vector3.Cross(Vector3.up, KJFHGALPJLK);
		if (!KHJMECKLPGG(vector) || vector.sqrMagnitude < 0.0001f)
		{
			vector = Vector3.right;
		}
		vector.Normalize();
		Vector3 localBrightnessCenterOffset = LBMHMAJPAPD.localBrightnessCenterOffset;
		Vector3 vector2 = AIKBEILBMJH + vector * localBrightnessCenterOffset.x + Vector3.up * localBrightnessCenterOffset.y + KJFHGALPJLK * localBrightnessCenterOffset.z;
		LBMHMAJPAPD.debugLocalBrightnessCenterWS = vector2;
		LBMHMAJPAPD.debugLocalBrightnessParams = new Vector4(flag ? 1f : 0f, Mathf.Max(0f, LBMHMAJPAPD.localBrightnessRadius), Mathf.Max(0f, LBMHMAJPAPD.localBrightnessEdgeFeather), num2);
		PJOGGEJNJEP.FCIOGIHNHCC(flag, num2, vector2, LBMHMAJPAPD.localBrightnessRadius, LBMHMAJPAPD.localBrightnessEdgeFeather, LBMHMAJPAPD.localBrightnessExposure, LBMHMAJPAPD.localBrightnessTint, LBMHMAJPAPD.localBrightnessHighlightProtection);
	}

	private static bool KHJMECKLPGG(float IMBDBDFDNLH)
	{
		if (!float.IsNaN(IMBDBDFDNLH))
		{
			return !float.IsInfinity(IMBDBDFDNLH);
		}
		return false;
	}

	private void PPAEFOELHDH()
	{
		FAMNIIHLIKJ();
		PHPMHEOOHNM(ECACABAAFDJ: false);
		LAODDNOGHGH();
		GDLEOKDBOJD = null;
	}

	private void AGHKBMBAMGP()
	{
		if (!(LBMHMAJPAPD == null))
		{
			LBMHMAJPAPD.CKIBPKBPLAF(null, PNAFBEGGKLB, FAMPAONEHMP);
			FNPENBDGLOA = CMACOHDLIIK();
			if (PNAFBEGGKLB != null)
			{
				Vector3 upwards = ((Mathf.Abs(Vector3.Dot(FNPENBDGLOA, Vector3.up)) > 0.95f) ? Vector3.forward : Vector3.up);
				PNAFBEGGKLB.rotation = Quaternion.LookRotation(FNPENBDGLOA, upwards);
			}
		}
	}

	public void HKNEPIEJNNK(KLEJAKJNEKA IMKMEEMFBJP)
	{
		if (IMKMEEMFBJP == null)
		{
			return;
		}
		GDLEOKDBOJD = IMKMEEMFBJP.FMFKPIGFEJD;
		if (!(GDLEOKDBOJD == null))
		{
			FMKGPKBPBFD();
			if (!IMKMEEMFBJP.MPLBMOBPADA(out var BPNAMLNEDMJ) || BPNAMLNEDMJ == null)
			{
				BPNAMLNEDMJ = GDLEOKDBOJD.gameObject;
			}
			EKNJBKGBBFO(BPNAMLNEDMJ);
			AGHKBMBAMGP();
			FEKGFMMFGLM();
			PHPMHEOOHNM(ECACABAAFDJ: true);
		}
	}

	private Transform NBBCDDKLLPK()
	{
		if (DarKovGameRoot.Ins != null && DarKovGameRoot.Ins.PlayerRoot != null)
		{
			return DarKovGameRoot.Ins.PlayerRoot.transform;
		}
		return GDLEOKDBOJD;
	}

	private Vector3 FGLMLPNDGIK(Vector3 AIKBEILBMJH, bool EOOEFHAFLAP, Vector3 GLEANFADPDA)
	{
		if (EOOEFHAFLAP && FHNJHKLAAPP(GLEANFADPDA - AIKBEILBMJH, out var PJCKKKAHKJH))
		{
			FCPAAEOOLIN = PJCKKKAHKJH;
			HKKAOMABIBN = true;
			return PJCKKKAHKJH;
		}
		if (HKKAOMABIBN && FHNJHKLAAPP(FCPAAEOOLIN, out PJCKKKAHKJH))
		{
			FCPAAEOOLIN = PJCKKKAHKJH;
			return PJCKKKAHKJH;
		}
		PJCKKKAHKJH = (FCPAAEOOLIN = FLOHJNOONAP());
		HKKAOMABIBN = true;
		return PJCKKKAHKJH;
	}

	public void HIIHJLINEFP()
	{
		if (!(GDLEOKDBOJD == null) && !(LBMHMAJPAPD == null) && !(PlayerCharacterShadowController.CLMHKIKNFKA != LBMHMAJPAPD))
		{
			FEKGFMMFGLM();
		}
	}

	private void LAODDNOGHGH()
	{
		if (LEILNCNJPHN != null)
		{
			LEILNCNJPHN.SetActive(value: false);
			UnityEngine.Object.Destroy(LEILNCNJPHN);
		}
		LEILNCNJPHN = null;
		FAMPAONEHMP = null;
		PNAFBEGGKLB = null;
		FNPENBDGLOA = IANJBALJCNC;
		FCPAAEOOLIN = Vector3.zero;
		HKKAOMABIBN = false;
	}

	private static bool KHJMECKLPGG(Vector3 IMBDBDFDNLH)
	{
		if (KHJMECKLPGG(IMBDBDFDNLH.x) && KHJMECKLPGG(IMBDBDFDNLH.y))
		{
			return KHJMECKLPGG(IMBDBDFDNLH.z);
		}
		return false;
	}

	private void NEKGBCJJAAP(PlayerCharacterShadowController OINGEAGOEFI)
	{
		if (!(OINGEAGOEFI == null) && !OOOGDMDCEAK)
		{
			FIDJNKCMCPJ = OINGEAGOEFI.enabled;
			PDLJMEJHCEL = OINGEAGOEFI.enablePlayerShadow;
			IIJJPFBMOGK = OINGEAGOEFI.removeFromMainLightShadowMap;
			OFJGIIDKCKB = OINGEAGOEFI.projectionMode;
			BHJJDODKCIF = OINGEAGOEFI.directionSource;
			NLBDAOIGHNN = OINGEAGOEFI.directionTransform;
			KOLOLLENLFO = OINGEAGOEFI.lightTransform;
			CLDEIMLFONH = OINGEAGOEFI.lookAtTarget;
			NAIEGHFGDPD = OINGEAGOEFI.targetOffset;
			EGIJDAHFKHN = OINGEAGOEFI.shadowCenterOffset;
			BFPMKJMAHEF = OINGEAGOEFI.darKovLightHeightOffset;
			HEPCGCLLACJ = OINGEAGOEFI.autoCollectRenderers;
			NIJCNGDCNAH = OINGEAGOEFI.rendererLayerMask;
			OOOGDMDCEAK = true;
		}
	}

	private static Light PKGIBJBAPEF()
	{
		Light sun = RenderSettings.sun;
		if (sun != null && sun.type == LightType.Directional && sun.isActiveAndEnabled)
		{
			return sun;
		}
		GameObject gameObject = GameObject.Find("_LightSetting");
		Transform transform = ((gameObject != null) ? gameObject.transform.Find("main_light") : null);
		Light light = ((transform != null) ? transform.GetComponent<Light>() : null);
		if (!(light != null) || light.type != LightType.Directional || !light.isActiveAndEnabled)
		{
			return null;
		}
		return light;
	}

	private static bool FHNJHKLAAPP(Vector3 MAFGBGEHLBJ, out Vector3 PJCKKKAHKJH)
	{
		MAFGBGEHLBJ.y = 0f;
		if (!KHJMECKLPGG(MAFGBGEHLBJ) || MAFGBGEHLBJ.sqrMagnitude < 0.0001f)
		{
			PJCKKKAHKJH = Vector3.zero;
			return false;
		}
		PJCKKKAHKJH = MAFGBGEHLBJ.normalized;
		return KHJMECKLPGG(PJCKKKAHKJH);
	}

	public unsafe override void GCOIBHGFMOC()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ < (int)(*(short*)(nint)checked(/*Error near IL_0003: Stack underflow*/ * /*Error near IL_0003: Stack underflow*/)))
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private Vector3 CMACOHDLIIK()
	{
		Light light = PKGIBJBAPEF();
		if (light != null)
		{
			Vector3 forward = light.transform.forward;
			if (KHJMECKLPGG(forward) && forward.sqrMagnitude >= 0.0001f)
			{
				return forward.normalized;
			}
		}
		Vector3 iMBDBDFDNLH = ((LBMHMAJPAPD != null) ? LBMHMAJPAPD.outdoorShadowDirection : IANJBALJCNC);
		if (!KHJMECKLPGG(iMBDBDFDNLH) || iMBDBDFDNLH.sqrMagnitude < 0.0001f)
		{
			return IANJBALJCNC;
		}
		return iMBDBDFDNLH.normalized;
	}

	private void EKNJBKGBBFO(GameObject OOPAPLMKGIB)
	{
		if (!(LBMHMAJPAPD != null) && !(OOPAPLMKGIB == null))
		{
			LBMHMAJPAPD = OOPAPLMKGIB.GetComponent<PlayerCharacterShadowController>();
			if (LBMHMAJPAPD == null)
			{
				LBMHMAJPAPD = OOPAPLMKGIB.AddComponent<PlayerCharacterShadowController>();
				DMIJKNAGMMB = true;
			}
			NEKGBCJJAAP(LBMHMAJPAPD);
			LBMHMAJPAPD.enabled = true;
		}
	}

	private void FEKGFMMFGLM()
	{
		if (!(GDLEOKDBOJD == null) && !(LBMHMAJPAPD == null) && !(FAMPAONEHMP == null) && !(PNAFBEGGKLB == null))
		{
			Vector3 position = GDLEOKDBOJD.position;
			FAMPAONEHMP.position = position;
			FAMPAONEHMP.rotation = GDLEOKDBOJD.rotation;
			bool eOOEFHAFLAP = DEBMMNGMFPI(out var GLEANFADPDA);
			Vector3 kJFHGALPJLK = FGLMLPNDGIK(position, eOOEFHAFLAP, GLEANFADPDA);
			FCHPMLILADO(kJFHGALPJLK);
			OCKJDBOIDCM(position, kJFHGALPJLK);
		}
	}

	private Vector3 FLOHJNOONAP()
	{
		if (GDLEOKDBOJD != null && FHNJHKLAAPP(GDLEOKDBOJD.forward, out var PJCKKKAHKJH))
		{
			return PJCKKKAHKJH;
		}
		return Vector3.forward;
	}

	public override void LPGHBBNLIFA()
	{
	}

	private void FCHPMLILADO(Vector3 KJFHGALPJLK)
	{
		Vector3 vector = FNPENBDGLOA;
		if (!KHJMECKLPGG(vector) || vector.sqrMagnitude < 0.0001f)
		{
			vector = IANJBALJCNC;
		}
		vector.Normalize();
		float f = Mathf.Clamp(LBMHMAJPAPD.indoorShadowPitch, 1f, 89f) * ((float)Math.PI / 180f);
		float num = Mathf.Cos(f);
		Vector3 vector2 = -KJFHGALPJLK;
		Vector3 vector3 = new Vector3(vector2.x * num, 0f - Mathf.Sin(f), vector2.z * num);
		if (!KHJMECKLPGG(vector3) || vector3.sqrMagnitude < 0.0001f)
		{
			vector3 = vector;
		}
		vector3.Normalize();
		Vector3 vector4 = Vector3.Slerp(vector, vector3, Mathf.Clamp01(LBMHMAJPAPD.AAOKNCBCKDF));
		if (!KHJMECKLPGG(vector4) || vector4.sqrMagnitude < 0.0001f)
		{
			vector4 = vector;
		}
		vector4.Normalize();
		Vector3 upwards = ((Mathf.Abs(Vector3.Dot(vector4, Vector3.up)) > 0.95f) ? Vector3.forward : Vector3.up);
		PNAFBEGGKLB.rotation = Quaternion.LookRotation(vector4, upwards);
	}

	public unsafe void LBDLCCAFBDM(KLEJAKJNEKA IMKMEEMFBJP)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ < (int)(*(short*)(nint)checked(/*Error near IL_0003: Stack underflow*/ * /*Error near IL_0003: Stack underflow*/)))
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void PHPMHEOOHNM(bool ECACABAAFDJ)
	{
		if (PlayerCharacterShadowFeature.DMHGNMMOILF(out var JCBPLPAGNLE) && JCBPLPAGNLE != null)
		{
			JCBPLPAGNLE.ICGIODECPKP(ECACABAAFDJ);
		}
		if (!ECACABAAFDJ)
		{
			PlayerCharacterShadowFeature.ECCBPDGFKOE();
		}
	}

	public void OKGJPLHBPJC(KLEJAKJNEKA IMKMEEMFBJP)
	{
	}

	private bool DEBMMNGMFPI(out Vector3 GLEANFADPDA)
	{
		GLEANFADPDA = Vector3.zero;
		Camera camera = ((DMAIBPDOCDD.GOCAFCKIFMO != null) ? DMAIBPDOCDD.GOCAFCKIFMO.BABHLDFLEFC : null);
		Vector2 iGMLPMEPABC = PHLALMOHEID.NJDAHKKCOKB?.GNFKCACBMDO?.HHEJPFBKEEO ?? ((Vector2)Input.mousePosition);
		if (camera != null && GDLEOKDBOJD != null && AHPEGDPMPOL.BOFAFPKGFBK(camera, iGMLPMEPABC, GDLEOKDBOJD.position.y, out GLEANFADPDA))
		{
			return true;
		}
		return false;
	}

	private void FMKGPKBPBFD()
	{
		if (LEILNCNJPHN == null)
		{
			LEILNCNJPHN = new GameObject("PlayerCharacterShadowRuntime");
			Transform transform = NBBCDDKLLPK();
			if (transform != null)
			{
				LEILNCNJPHN.transform.SetParent(transform, worldPositionStays: true);
			}
		}
		if (FAMPAONEHMP == null)
		{
			GameObject gameObject = new GameObject("PlayerCharacterShadow_Target");
			gameObject.transform.SetParent(LEILNCNJPHN.transform, worldPositionStays: true);
			FAMPAONEHMP = gameObject.transform;
		}
		if (PNAFBEGGKLB == null)
		{
			GameObject gameObject2 = new GameObject("PlayerCharacterShadow_Direction");
			gameObject2.transform.SetParent(LEILNCNJPHN.transform, worldPositionStays: true);
			PNAFBEGGKLB = gameObject2.transform;
			PNAFBEGGKLB.rotation = Quaternion.LookRotation(IANJBALJCNC, Vector3.up);
		}
	}

	private void FAMNIIHLIKJ()
	{
		if (LBMHMAJPAPD == null)
		{
			return;
		}
		LBMHMAJPAPD.enablePlayerShadow = false;
		LBMHMAJPAPD.CODNNHOOOKF();
		LBMHMAJPAPD.BMNKHHIKGFB();
		LBMHMAJPAPD.AHJILFGCABC();
		LBMHMAJPAPD.CFMFIIMIMOG(null, PNAFBEGGKLB, FAMPAONEHMP);
		if (DMIJKNAGMMB)
		{
			LBMHMAJPAPD.enabled = false;
			UnityEngine.Object.Destroy(LBMHMAJPAPD);
		}
		else if (OOOGDMDCEAK)
		{
			LBMHMAJPAPD.enablePlayerShadow = PDLJMEJHCEL;
			LBMHMAJPAPD.removeFromMainLightShadowMap = IIJJPFBMOGK;
			LBMHMAJPAPD.projectionMode = OFJGIIDKCKB;
			LBMHMAJPAPD.directionSource = BHJJDODKCIF;
			LBMHMAJPAPD.directionTransform = NLBDAOIGHNN;
			LBMHMAJPAPD.lightTransform = KOLOLLENLFO;
			LBMHMAJPAPD.lookAtTarget = CLDEIMLFONH;
			LBMHMAJPAPD.targetOffset = NAIEGHFGDPD;
			LBMHMAJPAPD.shadowCenterOffset = EGIJDAHFKHN;
			LBMHMAJPAPD.darKovLightHeightOffset = BFPMKJMAHEF;
			LBMHMAJPAPD.autoCollectRenderers = HEPCGCLLACJ;
			LBMHMAJPAPD.rendererLayerMask = NIJCNGDCNAH;
			LBMHMAJPAPD.enabled = FIDJNKCMCPJ;
			if (LBMHMAJPAPD.enabled)
			{
				LBMHMAJPAPD.NGLNMLDDDPF();
			}
		}
		LBMHMAJPAPD = null;
		DMIJKNAGMMB = false;
		OOOGDMDCEAK = false;
	}
}
