using System;
using Azur.Gameplay.Core.Asset;
using Lens.Framework.Extension;
using Lens.Framework.UI.Events;
using UnityEngine;

[ExecuteInEditMode]
public class FacialExpression : MonoBehaviour
{
	[Serializable]
	public class ChangeIndexEvent : UnityEvent2<int, int>
	{
	}

	private static readonly int PropertyID_Index = Shader.PropertyToID("_BaseMap");

	private static readonly int HighLight_Rot = Shader.PropertyToID("_RotateAngle1");

	[SerializeField]
	private string pupilName;

	public int eyePupil_l_index = -1;

	public int eyePupil_r_index = -1;

	public int eye_l_index = -1;

	public int eye_r_index = -1;

	public int cheek_m_index = -1;

	public int mouth_m_index = -1;

	public int sign_a_l_index = -1;

	public int sign_b_l_index = -1;

	public int sign_a_r_index = -1;

	public int sign_b_r_index = -1;

	private int eyePupil_l_index_last;

	private int eyePupil_r_index_last;

	private int eye_l_index_last;

	private int eye_r_index_last;

	private int cheek_m_index_last;

	private int mouth_m_index_last;

	private int sign_a_l_index_last;

	private int sign_b_l_index_last;

	private int sign_a_r_index_last;

	private int sign_b_r_index_last;

	[Space(10f)]
	[SerializeField]
	private Renderer eyePupil_l_rdr;

	[SerializeField]
	private Renderer eyePupil_r_rdr;

	[SerializeField]
	private Renderer eye_l_rdr;

	[SerializeField]
	private Renderer eye_r_rdr;

	[SerializeField]
	private Renderer cheek_m_rdr;

	[SerializeField]
	private Renderer mouth_m_rdr;

	[SerializeField]
	private Renderer sign_a_l_rdr;

	[SerializeField]
	private Renderer sign_b_l_rdr;

	[SerializeField]
	private Renderer sign_a_r_rdr;

	[SerializeField]
	private Renderer sign_b_r_rdr;

	private MaterialPropertyBlock eyePupil_l_mpb;

	private MaterialPropertyBlock eyePupil_r_mpb;

	private MaterialPropertyBlock eye_l_mpb;

	private MaterialPropertyBlock eye_r_mpb;

	private MaterialPropertyBlock cheek_m_mpb;

	private MaterialPropertyBlock mouth_m_mpb;

	private MaterialPropertyBlock sign_a_l_mpb;

	private MaterialPropertyBlock sign_b_l_mpb;

	private MaterialPropertyBlock sign_a_r_mpb;

	private MaterialPropertyBlock sign_b_r_mpb;

	[Space(15f)]
	public float eyePupil_OffsetX = 10f;

	public float eyePupil_OffsetY = 10f;

	private Transform eyePupil_l_tran;

	[Space(5f)]
	[Range(-1f, 1f)]
	public float eyePupil_l_rotX;

	[Range(-1f, 1f)]
	public float eyePupil_l_rotY;

	[Range(0.5f, 1.5f)]
	public float eyePupil_l_scaleX = 1f;

	[Range(0.5f, 1.5f)]
	public float eyePupil_l_scaleY = 1f;

	private Transform eyePupil_r_tran;

	[Space(5f)]
	[Range(-1f, 1f)]
	public float eyePupil_r_rotX;

	[Range(-1f, 1f)]
	public float eyePupil_r_rotY;

	[Range(0.5f, 1.5f)]
	public float eyePupil_r_scaleX = 1f;

	[Range(0.5f, 1.5f)]
	public float eyePupil_r_scaleY = 1f;

	[Space(5f)]
	[Range(-180f, 180f)]
	public float highLight_l_rot;

	[Range(-180f, 180f)]
	public float highLight_r_rot;

	private AssetOperation eyePupil_l_tex;

	private AssetOperation eyePupil_r_tex;

	private AssetOperation eye_l_tex;

	private AssetOperation eye_r_tex;

	private AssetOperation mouth_m_tex;

	private AssetOperation cheek_m_tex;

	private AssetOperation sign_a_l_tex;

	private AssetOperation sign_a_r_tex;

	private AssetOperation sign_b_l_tex;

	private AssetOperation sign_b_r_tex;

	private Texture nullTex;

	[SerializeField]
	private ChangeIndexEvent m_OnChangeIndexEvent = new ChangeIndexEvent();

	public ChangeIndexEvent changeIndexEvent => m_OnChangeIndexEvent;

	private void OnEnable()
	{
		SetupIndex();
		SetupMPB();
	}

	private void OnDestroy()
	{
		m_OnChangeIndexEvent?.RemoveAllListeners();
		ReleaseTex();
	}

	private void LateUpdate()
	{
		if ((bool)eyePupil_l_tran)
		{
			eyePupil_l_tran.localRotation = Quaternion.Euler(eyePupil_l_rotY * eyePupil_OffsetY, (0f - eyePupil_l_rotX) * eyePupil_OffsetX, 0f);
			eyePupil_l_tran.localScale = new Vector3(eyePupil_l_scaleX, eyePupil_l_scaleY, 1f);
		}
		if ((bool)eyePupil_r_tran)
		{
			eyePupil_r_tran.localRotation = Quaternion.Euler(eyePupil_r_rotY * eyePupil_OffsetY, (0f - eyePupil_r_rotX) * eyePupil_OffsetX, 0f);
			eyePupil_r_tran.localScale = new Vector3(eyePupil_r_scaleX, eyePupil_r_scaleY, 1f);
		}
		UpdateHighLight();
		UpdateTexture("Eye", ref eye_l_index, ref eye_l_index_last, ref eye_l_mpb, ref eye_l_rdr, ref eye_l_tex);
		UpdateTexture("Eye", ref eye_r_index, ref eye_r_index_last, ref eye_r_mpb, ref eye_r_rdr, ref eye_r_tex);
		UpdateTexture("Cheek", ref cheek_m_index, ref cheek_m_index_last, ref cheek_m_mpb, ref cheek_m_rdr, ref mouth_m_tex);
		UpdateTexture("Mouth", ref mouth_m_index, ref mouth_m_index_last, ref mouth_m_mpb, ref mouth_m_rdr, ref cheek_m_tex);
		UpdateTexture("Sign", ref sign_a_l_index, ref sign_a_l_index_last, ref sign_a_l_mpb, ref sign_a_l_rdr, ref sign_a_l_tex);
		UpdateTexture("Sign", ref sign_b_l_index, ref sign_b_l_index_last, ref sign_b_l_mpb, ref sign_b_l_rdr, ref sign_a_r_tex);
		UpdateTexture("Sign", ref sign_a_r_index, ref sign_a_r_index_last, ref sign_a_r_mpb, ref sign_a_r_rdr, ref sign_b_l_tex);
		UpdateTexture("Sign", ref sign_b_r_index, ref sign_b_r_index_last, ref sign_b_r_mpb, ref sign_b_r_rdr, ref sign_b_r_tex);
	}

	private void UpdateHighLight()
	{
		if (eyePupil_l_rdr != null)
		{
			eyePupil_l_mpb.SetFloat(HighLight_Rot, highLight_l_rot);
			eyePupil_l_rdr.AZSetPropertyBlock("FacialExpression", eyePupil_l_mpb);
		}
		if (eyePupil_l_rdr != null)
		{
			eyePupil_r_mpb.SetFloat(HighLight_Rot, highLight_r_rot);
			eyePupil_r_rdr.AZSetPropertyBlock("FacialExpression", eyePupil_r_mpb);
		}
	}

	private void UpdateTexture(string key, ref int index, ref int index_last, ref MaterialPropertyBlock mpb, ref Renderer rdr, ref AssetOperation tex)
	{
		if (!rdr || index == index_last)
		{
			return;
		}
		if (index > -1)
		{
			string address = ((!key.Equals("EyePupil")) ? $"Character/Expression/{key}/tex_{index}.tga" : $"Character/Expression/Pupil/{pupilName}/tex_{index}.tga");
			tex.Dispose();
			tex = AssetManager.Instance.LoadAssetSync<Texture>(address, EAssetOperationModule.Render);
			Texture asset = tex.GetAsset<Texture>();
			if (asset != null)
			{
				mpb.SetTexture(PropertyID_Index, asset);
				rdr.AZSetPropertyBlock("FacialExpression", mpb);
				rdr.enabled = true;
			}
			else
			{
				rdr.enabled = false;
			}
		}
		else if (!key.Equals("EyePupil"))
		{
			rdr.enabled = false;
		}
		index_last = index;
		if (key.Equals("EyePupil"))
		{
			changeIndexEvent.Invoke(eyePupil_l_index, eyePupil_r_index);
		}
	}

	private void SetupIndex()
	{
		eyePupil_l_index_last = eyePupil_l_index;
		eyePupil_r_index_last = eyePupil_r_index;
		eye_l_index_last = eye_l_index;
		eye_r_index_last = eye_r_index;
		cheek_m_index_last = cheek_m_index;
		mouth_m_index_last = mouth_m_index;
		sign_a_l_index_last = sign_a_l_index;
		sign_b_l_index_last = sign_b_l_index;
		sign_a_r_index_last = sign_a_r_index;
		sign_b_r_index_last = sign_b_r_index;
	}

	private void SetupMPB()
	{
		eyePupil_l_mpb = new MaterialPropertyBlock();
		eyePupil_r_mpb = new MaterialPropertyBlock();
		eye_l_mpb = new MaterialPropertyBlock();
		eye_r_mpb = new MaterialPropertyBlock();
		cheek_m_mpb = new MaterialPropertyBlock();
		mouth_m_mpb = new MaterialPropertyBlock();
		sign_a_l_mpb = new MaterialPropertyBlock();
		sign_b_l_mpb = new MaterialPropertyBlock();
		sign_a_r_mpb = new MaterialPropertyBlock();
		sign_b_r_mpb = new MaterialPropertyBlock();
	}

	public void SetupComponent()
	{
		MeshRenderer[] componentsInChildren = GetComponentsInChildren<MeshRenderer>();
		foreach (MeshRenderer meshRenderer in componentsInChildren)
		{
			switch (meshRenderer.name)
			{
			case "mesh_eye_l":
				eye_l_rdr = meshRenderer;
				eye_l_rdr.enabled = false;
				continue;
			case "mesh_eye_r":
				eye_r_rdr = meshRenderer;
				eye_r_rdr.enabled = false;
				continue;
			case "mesh_cheek_m":
				cheek_m_rdr = meshRenderer;
				cheek_m_rdr.enabled = false;
				continue;
			case "mesh_mouth_m":
				mouth_m_rdr = meshRenderer;
				mouth_m_rdr.enabled = false;
				continue;
			case "mesh_sign_a_l":
				sign_a_l_rdr = meshRenderer;
				sign_a_l_rdr.enabled = false;
				continue;
			case "mesh_sign_b_l":
				sign_b_l_rdr = meshRenderer;
				sign_b_l_rdr.enabled = false;
				continue;
			case "mesh_sign_a_r":
				sign_a_r_rdr = meshRenderer;
				sign_a_r_rdr.enabled = false;
				continue;
			case "mesh_sign_b_r":
				sign_b_r_rdr = meshRenderer;
				sign_b_r_rdr.enabled = false;
				continue;
			}
			if (meshRenderer.name.Contains("eye_l") || meshRenderer.name.Contains("eyel"))
			{
				eyePupil_l_tran = meshRenderer.transform.parent.parent;
				eyePupil_l_rdr = meshRenderer;
				eyePupil_l_rdr.enabled = true;
				pupilName = GetPupilNameByItemName(meshRenderer.name);
				Transform transform = eyePupil_l_tran.parent.parent.FindInChildren("EyeRotOffset", includeHidden: true);
				eyePupil_OffsetX = (0f - transform.localPosition.x) * 100f;
				eyePupil_OffsetY = transform.localPosition.y * 100f;
			}
			else if (meshRenderer.name.Contains("eye_r") || meshRenderer.name.Contains("eyer"))
			{
				eyePupil_r_tran = meshRenderer.transform.parent.parent;
				eyePupil_r_rdr = meshRenderer;
				eyePupil_r_rdr.enabled = true;
			}
		}
	}

	private string GetPupilNameByItemName(string itemName)
	{
		string[] array = itemName.Split('_');
		string text = "";
		if (array[1] == "girl")
		{
			text = "04";
		}
		else
		{
			text = ((!(array[1] == "loli")) ? array[1] : "03");
		}
		string text2 = "";
		if (array[2] == "rorokha")
		{
			text2 = "108002";
		}
		else
		{
			text2 = ((!(array[2] == "terara")) ? array[2] : "108001");
		}
		return string.Join("_", text, text2, array[3]);
	}

	private void ReleaseTex()
	{
		eyePupil_l_tex.Dispose();
		eyePupil_r_tex.Dispose();
		eye_l_tex.Dispose();
		eye_r_tex.Dispose();
		cheek_m_tex.Dispose();
		mouth_m_tex.Dispose();
		sign_a_l_tex.Dispose();
		sign_a_r_tex.Dispose();
		sign_b_l_tex.Dispose();
		sign_b_r_tex.Dispose();
	}
}
