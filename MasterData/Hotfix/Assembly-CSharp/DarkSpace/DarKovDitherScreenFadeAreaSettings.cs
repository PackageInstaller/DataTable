using System;
using System.Collections.Generic;
using UnityEngine;

namespace DarkSpace;

[DisallowMultipleComponent]
public sealed class DarKovDitherScreenFadeAreaSettings : MonoBehaviour
{
	[Serializable]
	private struct RadiusSettings
	{
		[Min(0f)]
		public float InnerRadius;

		[Min(0.01f)]
		public float OuterRadius;

		public Vector2 Value => new Vector2(Mathf.Clamp(InnerRadius, 0f, Mathf.Max(0.01f, OuterRadius)), Mathf.Max(0.01f, OuterRadius));

		public void LACLIAFNBKE()
		{
			FEFCMDCNIAL(new Vector2(InnerRadius, OuterRadius));
		}

		public void FEFCMDCNIAL(Vector2 IMBDBDFDNLH)
		{
			OuterRadius = Mathf.Max(0.01f, IMBDBDFDNLH.y);
			InnerRadius = Mathf.Clamp(IMBDBDFDNLH.x, 0f, OuterRadius);
		}
	}

	[SerializeField]
	[Header("圆形消隐范围")]
	private RadiusSettings area1;

	[SerializeField]
	private RadiusSettings area2;

	[SerializeField]
	private RadiusSettings area3;

	[SerializeField]
	private RadiusSettings area4;

	[Header("物件高度消隐（运行时可调，单位：世界单位）")]
	[Tooltip("高度差达到此值时，禁用整个物件的消隐。运行时修改在下一次更新生效。")]
	[SerializeField]
	private float heightDisableGap = 20f;

	[SerializeField]
	[Tooltip("高度差降至此值时，撤销高度禁用，恢复物件的消隐资格。")]
	private float heightRestoreGap = 19.5f;

	[Header("场景预览")]
	[SerializeField]
	[Range(1f, 4f)]
	private int previewArea = 1;

	[Range(12f, 128f)]
	[SerializeField]
	private int previewSegments = 48;

	private bool AJJPLEBGILH;

	public float GGLLOGABKCA => heightDisableGap;

	public float OBLCHAKONKG => heightRestoreGap;

	public int DPIFHKNOOIK
	{
		get
		{
			return previewArea;
		}
		set
		{
			previewArea = Mathf.Clamp(value, 1, 4);
		}
	}

	public void OMBGEHJKCHB(IList<Vector2> FFJPJFPNKMB)
	{
		if (!AJJPLEBGILH && FFJPJFPNKMB != null && FFJPJFPNKMB.Count >= 4)
		{
			area1.FEFCMDCNIAL(FFJPJFPNKMB.get_Item(0));
			area2.FEFCMDCNIAL(FFJPJFPNKMB.get_Item(1));
			area3.FEFCMDCNIAL(FFJPJFPNKMB.get_Item(2));
			area4.FEFCMDCNIAL(FFJPJFPNKMB.get_Item(3));
			AJJPLEBGILH = true;
		}
	}

	private static Vector3 EFLEJBLAPAN(Camera NBKOHMKKJII, Vector2 OEKBDIEELED, Vector2 KKLLNAOJDIL, float KABDNJFGKME, float DHGMFPJDFNG)
	{
		Vector2 vector = OEKBDIEELED + new Vector2(Mathf.Cos(DHGMFPJDFNG) * KKLLNAOJDIL.x, Mathf.Sin(DHGMFPJDFNG) * KKLLNAOJDIL.y);
		return NBKOHMKKJII.ViewportToWorldPoint(new Vector3(vector.x, vector.y, KABDNJFGKME));
	}

	private void OnDrawGizmosSelected()
	{
		Camera camera = AEPBCEIOEAI.EIAFEBKMFFJ;
		if (camera == null)
		{
			camera = Camera.main;
		}
		if (!(camera == null) && AEPBCEIOEAI.HMBHCJBBEBO(previewArea, out var FHPEIBHNCNJ) && AEPBCEIOEAI.DDGAKBEPMKK(camera, FHPEIBHNCNJ, out var CLAPMGOLBMG))
		{
			float z = camera.WorldToViewportPoint(FHPEIBHNCNJ.LGGFOHPKGBI).z;
			if (!(z <= camera.nearClipPlane))
			{
				Color color = Gizmos.color;
				Gizmos.color = ((previewArea <= 2) ? new Color(0.15f, 0.9f, 1f, 1f) : new Color(1f, 0.65f, 0.1f, 1f));
				OLCFLMPFMPL(camera, CLAPMGOLBMG.AFHEICMMMNH, CLAPMGOLBMG.EMMLLMCKAIC, z);
				Gizmos.color = new Color(Gizmos.color.r, Gizmos.color.g, Gizmos.color.b, 0.55f);
				OLCFLMPFMPL(camera, CLAPMGOLBMG.AFHEICMMMNH, CLAPMGOLBMG.EMMLLMCKAIC * CLAPMGOLBMG.AMKGOJBJIKL, z);
				Vector2 vector = CLAPMGOLBMG.EMMLLMCKAIC * 0.05f;
				FAMEOAAFMJP(camera, CLAPMGOLBMG.AFHEICMMMNH - new Vector2(vector.x, 0f), CLAPMGOLBMG.AFHEICMMMNH + new Vector2(vector.x, 0f), z);
				FAMEOAAFMJP(camera, CLAPMGOLBMG.AFHEICMMMNH - new Vector2(0f, vector.y), CLAPMGOLBMG.AFHEICMMMNH + new Vector2(0f, vector.y), z);
				Gizmos.color = color;
			}
		}
	}

	private void OnValidate()
	{
		area1.LACLIAFNBKE();
		area2.LACLIAFNBKE();
		area3.LACLIAFNBKE();
		area4.LACLIAFNBKE();
		previewArea = Mathf.Clamp(previewArea, 1, 4);
		previewSegments = Mathf.Clamp(previewSegments, 12, 128);
		if (!DFBFPIPEODI.NECKKMOICNO(heightDisableGap, heightRestoreGap))
		{
			heightDisableGap = 1f;
			heightRestoreGap = 0.5f;
			Debug.LogWarning("[DarKovDither] Height gaps must be finite and satisfy disable > restore >= 0; restored defaults.", this);
		}
	}

	private void OLCFLMPFMPL(Camera NBKOHMKKJII, Vector2 OEKBDIEELED, Vector2 KKLLNAOJDIL, float KABDNJFGKME)
	{
		if (!(KKLLNAOJDIL.x <= 0f) && !(KKLLNAOJDIL.y <= 0f))
		{
			int num = Mathf.Clamp(previewSegments, 12, 128);
			Vector3 vector = EFLEJBLAPAN(NBKOHMKKJII, OEKBDIEELED, KKLLNAOJDIL, KABDNJFGKME, 0f);
			for (int i = 1; i <= num; i++)
			{
				float dHGMFPJDFNG = (float)i * (float)Math.PI * 2f / (float)num;
				Vector3 vector2 = EFLEJBLAPAN(NBKOHMKKJII, OEKBDIEELED, KKLLNAOJDIL, KABDNJFGKME, dHGMFPJDFNG);
				Gizmos.DrawLine(vector, vector2);
				vector = vector2;
			}
		}
	}

	private static void FAMEOAAFMJP(Camera NBKOHMKKJII, Vector2 CONEILLICCH, Vector2 JCECOLIPJCB, float KABDNJFGKME)
	{
		Gizmos.DrawLine(NBKOHMKKJII.ViewportToWorldPoint(new Vector3(CONEILLICCH.x, CONEILLICCH.y, KABDNJFGKME)), NBKOHMKKJII.ViewportToWorldPoint(new Vector3(JCECOLIPJCB.x, JCECOLIPJCB.y, KABDNJFGKME)));
	}

	public bool GJKEBOMLJBN(int HAFHGKGKKKO, out Vector2 CBJMLLKCMJD)
	{
		switch (HAFHGKGKKKO)
		{
		case 1:
			CBJMLLKCMJD = area1.Value;
			return true;
		case 2:
			CBJMLLKCMJD = area2.Value;
			return true;
		case 3:
			CBJMLLKCMJD = area3.Value;
			return true;
		case 4:
			CBJMLLKCMJD = area4.Value;
			return true;
		default:
			CBJMLLKCMJD = Vector2.zero;
			return false;
		}
	}
}
