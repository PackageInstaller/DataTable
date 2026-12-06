using System;
using System.IO;
using Live2D.Cubism.Core;
using Live2D.Cubism.Framework.Expression;
using Live2D.Cubism.Framework.Motion;
using Live2D.Cubism.Framework.MotionFade;
using Live2D.Cubism.Framework.MouthMovement;
using Live2D.Cubism.Framework.Physics;
using Live2D.Cubism.Framework.Pose;
using Live2D.Cubism.Framework.Raycasting;
using Live2D.Cubism.Framework.UserData;
using Live2D.Cubism.Rendering;
using Live2D.Cubism.Rendering.Masking;
using UnityEngine;
using Utage;

namespace Live2D.Cubism.Framework.Json;

[Serializable]
public sealed class CubismModel3Json
{
	public delegate object GCBOAIHKJEP(Type LMBHOHNMDID, string AIAFJJENNMK);

	public delegate Material LNCHMJMFNBD(CubismModel3Json KLEKEKBHFIK, CubismDrawable HIGILGAGLBC);

	public delegate Texture2D LLOCFPBENKN(CubismModel3Json KLEKEKBHFIK, CubismDrawable HIGILGAGLBC);

	[Serializable]
	public struct SerializableFileReferences
	{
		[SerializeField]
		public string Moc;

		[SerializeField]
		public string[] Textures;

		[SerializeField]
		public string Pose;

		[SerializeField]
		public SerializableExpression[] Expressions;

		[SerializeField]
		public SerializableMotions Motions;

		[SerializeField]
		public string Physics;

		[SerializeField]
		public string UserData;

		[SerializeField]
		public string DisplayInfo;
	}

	[Serializable]
	public struct SerializableGroup
	{
		[SerializeField]
		public string Target;

		[SerializeField]
		public string Name;

		[SerializeField]
		public string[] Ids;
	}

	[Serializable]
	public struct SerializableExpression
	{
		[SerializeField]
		public string Name;

		[SerializeField]
		public string File;

		[SerializeField]
		public float FadeInTime;

		[SerializeField]
		public float FadeOutTime;
	}

	[Serializable]
	public struct SerializableMotions
	{
		[SerializeField]
		public string[] GroupNames;

		[SerializeField]
		public SerializableMotion[][] Motions;
	}

	[Serializable]
	public struct SerializableMotion
	{
		[SerializeField]
		public string File;

		[SerializeField]
		public string Sound;

		[SerializeField]
		public float FadeInTime;

		[SerializeField]
		public float FadeOutTime;
	}

	[Serializable]
	public struct SerializableHitArea
	{
		[SerializeField]
		public string Name;

		[SerializeField]
		public string Id;
	}

	[SerializeField]
	public int Version;

	[SerializeField]
	public SerializableFileReferences FileReferences;

	[SerializeField]
	public SerializableGroup[] Groups;

	[SerializeField]
	public SerializableHitArea[] HitAreas;

	[NonSerialized]
	private CubismPose3Json _pose3Json;

	[NonSerialized]
	private CubismExp3Json[] _expression3Jsons;

	[NonSerialized]
	private Texture2D[] _textures;

	public string AssetPath { get; private set; }

	private GCBOAIHKJEP LoadAssetAtPath { get; set; }

	public byte[] Moc3 => FEGNHPGFPFP<byte[]>(FileReferences.Moc);

	public CubismPose3Json Pose3Json
	{
		get
		{
			if (_pose3Json != null)
			{
				return _pose3Json;
			}
			string gBNJNJMGPCJ = (string.IsNullOrEmpty(FileReferences.Pose) ? null : FEGNHPGFPFP<string>(FileReferences.Pose));
			_pose3Json = CubismPose3Json.BCBIAEHOEBD(gBNJNJMGPCJ);
			return _pose3Json;
		}
	}

	public CubismExp3Json[] Expression3Jsons
	{
		get
		{
			if (FileReferences.Expressions == null)
			{
				return null;
			}
			if (_expression3Jsons == null)
			{
				_expression3Jsons = new CubismExp3Json[FileReferences.Expressions.Length];
				for (int i = 0; i < _expression3Jsons.Length; i++)
				{
					string dEGLGBMLCIP = (string.IsNullOrEmpty(FileReferences.Expressions[i].File) ? null : FEGNHPGFPFP<string>(FileReferences.Expressions[i].File));
					_expression3Jsons[i] = CubismExp3Json.BCBIAEHOEBD(dEGLGBMLCIP);
				}
			}
			return _expression3Jsons;
		}
	}

	public string Physics3Json
	{
		get
		{
			if (!string.IsNullOrEmpty(FileReferences.Physics))
			{
				return FEGNHPGFPFP<string>(FileReferences.Physics);
			}
			return null;
		}
	}

	public string UserData3Json
	{
		get
		{
			if (!string.IsNullOrEmpty(FileReferences.UserData))
			{
				return FEGNHPGFPFP<string>(FileReferences.UserData);
			}
			return null;
		}
	}

	public string DisplayInfo3Json
	{
		get
		{
			if (!string.IsNullOrEmpty(FileReferences.DisplayInfo))
			{
				return FEGNHPGFPFP<string>(FileReferences.DisplayInfo);
			}
			return null;
		}
	}

	public Texture2D[] Textures
	{
		get
		{
			if (_textures == null)
			{
				_textures = new Texture2D[FileReferences.Textures.Length];
				for (int i = 0; i < _textures.Length; i++)
				{
					_textures[i] = FEGNHPGFPFP<Texture2D>(FileReferences.Textures[i]);
				}
			}
			return _textures;
		}
	}

	public static CubismModel3Json PJEJAECPNLG(string AIAFJJENNMK)
	{
		return PJEJAECPNLG(AIAFJJENNMK, JBENFMHCGLN);
	}

	private T FEGNHPGFPFP<T>(string KJOBJGFMJFO) where T : class
	{
		string aIAFJJENNMK = Path.GetDirectoryName(AssetPath) + "/" + KJOBJGFMJFO;
		return LoadAssetAtPath(typeof(T), aIAFJJENNMK) as T;
	}

	public CubismModel GLJCPMCCDKO(bool DCCLNOKMGOE = false)
	{
		return GLJCPMCCDKO(AJMBKMEOOKC.OEIHADPIEGK, AJMBKMEOOKC.KEJCIPPHBGK, DCCLNOKMGOE);
	}

	private bool IMJLAENDMIJ(CubismParameter OHONBAIHFMB, string MHCLLDKNEPE)
	{
		if (Groups == null || Groups.Length == 0)
		{
			return false;
		}
		for (int i = 0; i < Groups.Length; i++)
		{
			if (Groups[i].Name != MHCLLDKNEPE || Groups[i].Ids == null)
			{
				continue;
			}
			for (int j = 0; j < Groups[i].Ids.Length; j++)
			{
				if (Groups[i].Ids[j] == OHONBAIHFMB.name)
				{
					return true;
				}
			}
		}
		return false;
	}

	private int CBBFNGNBNBI(CubismUserDataBody[] OMNMGNFELJK, string IHCHOJFOAAJ)
	{
		for (int i = 0; i < OMNMGNFELJK.Length; i++)
		{
			if (OMNMGNFELJK[i].Id == IHCHOJFOAAJ)
			{
				return i;
			}
		}
		return -1;
	}

	public static CubismModel3Json PJEJAECPNLG(string AIAFJJENNMK, GCBOAIHKJEP HPLCOGKFPIG)
	{
		if (!(HPLCOGKFPIG(typeof(string), AIAFJJENNMK) is string text))
		{
			return null;
		}
		CubismModel3Json cubismModel3Json = JsonUtility.FromJson<CubismModel3Json>(text);
		cubismModel3Json.AssetPath = AIAFJJENNMK;
		cubismModel3Json.LoadAssetAtPath = HPLCOGKFPIG;
		BFGDHFJBNEA bFGDHFJBNEA = FDPJLCKLLOP.LIOAKEPEPNH(text);
		if (!bFGDHFJBNEA.GMBACJEEACH("FileReferences").HEKPCLACADD(null).ContainsKey("Motions"))
		{
			return cubismModel3Json;
		}
		string[] array = bFGDHFJBNEA.GMBACJEEACH("FileReferences").GMBACJEEACH("Motions").DMCGJPNFABL()
			.ToArray();
		cubismModel3Json.FileReferences.Motions.GroupNames = array;
		int num = array.Length;
		cubismModel3Json.FileReferences.Motions.Motions = new SerializableMotion[num][];
		for (int i = 0; i < num; i++)
		{
			BFGDHFJBNEA bFGDHFJBNEA2 = bFGDHFJBNEA.GMBACJEEACH("FileReferences").GMBACJEEACH("Motions").GMBACJEEACH(array[i]);
			int num2 = bFGDHFJBNEA2.OEDODBGHECJ(null).ToArray().Length;
			cubismModel3Json.FileReferences.Motions.Motions[i] = new SerializableMotion[num2];
			for (int j = 0; j < num2; j++)
			{
				if (bFGDHFJBNEA2.GMBACJEEACH(j).HEKPCLACADD(null).ContainsKey("File"))
				{
					cubismModel3Json.FileReferences.Motions.Motions[i][j].File = bFGDHFJBNEA2.GMBACJEEACH(j).GMBACJEEACH("File").BAMKDPCGDHE();
				}
				if (bFGDHFJBNEA2.GMBACJEEACH(j).HEKPCLACADD(null).ContainsKey("Sound"))
				{
					cubismModel3Json.FileReferences.Motions.Motions[i][j].Sound = bFGDHFJBNEA2.GMBACJEEACH(j).GMBACJEEACH("Sound").BAMKDPCGDHE();
				}
				if (bFGDHFJBNEA2.GMBACJEEACH(j).HEKPCLACADD(null).ContainsKey("FadeInTime"))
				{
					cubismModel3Json.FileReferences.Motions.Motions[i][j].FadeInTime = bFGDHFJBNEA2.GMBACJEEACH(j).GMBACJEEACH("FadeInTime").PEJFEFKAJNC();
				}
				if (bFGDHFJBNEA2.GMBACJEEACH(j).HEKPCLACADD(null).ContainsKey("FadeOutTime"))
				{
					cubismModel3Json.FileReferences.Motions.Motions[i][j].FadeOutTime = bFGDHFJBNEA2.GMBACJEEACH(j).GMBACJEEACH("FadeOutTime").PEJFEFKAJNC();
				}
			}
		}
		return cubismModel3Json;
	}

	private CubismModel3Json()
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

	private static object JBENFMHCGLN(Type LMBHOHNMDID, string AIAFJJENNMK)
	{
		if (LMBHOHNMDID == typeof(byte[]))
		{
			TextAsset textAsset = Resources.Load(AIAFJJENNMK, typeof(TextAsset)) as TextAsset;
			if (!(textAsset != null))
			{
				return null;
			}
			return textAsset.bytes;
		}
		if (LMBHOHNMDID == typeof(string))
		{
			TextAsset textAsset2 = Resources.Load(AIAFJJENNMK, typeof(TextAsset)) as TextAsset;
			if (!(textAsset2 != null))
			{
				return null;
			}
			return textAsset2.text;
		}
		return Resources.Load(AIAFJJENNMK, LMBHOHNMDID);
	}

	public CubismModel GLJCPMCCDKO(LNCHMJMFNBD AOMMJBIOFKD, LLOCFPBENKN KJNNPEMKMGD, bool DCCLNOKMGOE = false)
	{
		byte[] moc = Moc3;
		if (moc == null)
		{
			return null;
		}
		CubismModel cubismModel = CubismModel.DFFBAAGHBAC(CubismMoc.PPBPJMIOEBD(moc));
		cubismModel.name = Path.GetFileNameWithoutExtension(FileReferences.Moc);
		CubismRenderController cubismRenderController = cubismModel.gameObject.AddComponent<CubismRenderController>();
		CubismRenderer[] array = cubismRenderController.KOGDDPLFAPL;
		CubismDrawable[] array2 = cubismModel.IEDCKKJPOEK;
		cubismRenderController.NOFLGMNDGJN = NHNJGNNINBE.BackToFrontOrder;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].IEDCOHHHLFK = AOMMJBIOFKD(this, array2[i]);
		}
		for (int j = 0; j < array.Length; j++)
		{
			array[j].LIOBPLBCILC = KJNNPEMKMGD(this, array2[j]);
		}
		if (HitAreas != null)
		{
			for (int k = 0; k < HitAreas.Length; k++)
			{
				for (int l = 0; l < array2.Length; l++)
				{
					if (array2[l].BJHIGAPDGBP == HitAreas[k].Id)
					{
						array2[l].gameObject.AddComponent<CubismHitDrawable>().Name = HitAreas[k].Name;
						array2[l].gameObject.AddComponent<CubismRaycastable>();
						break;
					}
				}
			}
		}
		CubismDisplayInfo3Json cubismDisplayInfo3Json = CubismDisplayInfo3Json.BCBIAEHOEBD(DisplayInfo3Json);
		CubismParameter[] array3 = cubismModel.BJMDHBMDEPI;
		for (int m = 0; m < array3.Length; m++)
		{
			if (IMJLAENDMIJ(array3[m], "EyeBlink"))
			{
				if (cubismModel.gameObject.GetComponent<CubismEyeBlinkController>() == null)
				{
					cubismModel.gameObject.AddComponent<CubismEyeBlinkController>().BlendMode = BCECNHDJHND.Multiply;
				}
				array3[m].gameObject.AddComponent<CubismEyeBlinkParameter>();
			}
			if (IMJLAENDMIJ(array3[m], "LipSync"))
			{
				if (cubismModel.gameObject.GetComponent<CubismMouthController>() == null)
				{
					cubismModel.gameObject.AddComponent<CubismMouthController>().BlendMode = BCECNHDJHND.Multiply;
				}
				array3[m].gameObject.AddComponent<CubismMouthParameter>();
			}
			if (cubismDisplayInfo3Json != null)
			{
				CubismDisplayInfoParameterName cubismDisplayInfoParameterName = array3[m].gameObject.AddComponent<CubismDisplayInfoParameterName>();
				cubismDisplayInfoParameterName.Name = cubismDisplayInfo3Json.Parameters[m].Name;
				cubismDisplayInfoParameterName.DisplayName = string.Empty;
			}
		}
		if (cubismDisplayInfo3Json != null)
		{
			CubismPart[] array4 = cubismModel.PCKGGIMNNOC;
			for (int n = 0; n < array4.Length; n++)
			{
				CubismDisplayInfoPartName cubismDisplayInfoPartName = array4[n].gameObject.AddComponent<CubismDisplayInfoPartName>();
				cubismDisplayInfoPartName.Name = cubismDisplayInfo3Json.Parts[n].Name;
				cubismDisplayInfoPartName.DisplayName = string.Empty;
			}
		}
		for (int num = 0; num < array2.Length; num++)
		{
			if (array2[num].MCJBFOBBBLL)
			{
				cubismModel.gameObject.AddComponent<CubismMaskController>();
				break;
			}
		}
		if (DCCLNOKMGOE)
		{
			if (cubismModel.gameObject.GetComponent<CubismUpdateController>() == null)
			{
				cubismModel.gameObject.AddComponent<CubismUpdateController>();
			}
			if (cubismModel.gameObject.GetComponent<CubismPoseController>() == null)
			{
				cubismModel.gameObject.AddComponent<CubismPoseController>();
			}
			if (cubismModel.gameObject.GetComponent<CubismExpressionController>() == null)
			{
				cubismModel.gameObject.AddComponent<CubismExpressionController>();
			}
			if (cubismModel.gameObject.GetComponent<CubismFadeController>() == null)
			{
				cubismModel.gameObject.AddComponent<CubismFadeController>();
			}
			if (cubismModel.gameObject.GetComponent<AdvGraphicObjectLive2D>() == null)
			{
				cubismModel.gameObject.AddComponent<AdvGraphicObjectLive2D>();
			}
			if (cubismModel.gameObject.GetComponent<Live2DLipSynch>() == null)
			{
				cubismModel.gameObject.AddComponent<Live2DLipSynch>();
			}
			if (cubismModel.gameObject.GetComponent<CubismAutoEyeBlinkInput>() == null)
			{
				cubismModel.gameObject.AddComponent<CubismAutoEyeBlinkInput>();
			}
			CubismEyeBlinkController cubismEyeBlinkController = cubismModel.gameObject.GetComponent<CubismEyeBlinkController>();
			if (cubismEyeBlinkController == null)
			{
				cubismEyeBlinkController = cubismModel.gameObject.AddComponent<CubismEyeBlinkController>();
			}
			cubismEyeBlinkController.BlendMode = BCECNHDJHND.Multiply;
			CubismMouthController cubismMouthController = cubismModel.gameObject.GetComponent<CubismMouthController>();
			if (cubismMouthController == null)
			{
				cubismMouthController = cubismModel.gameObject.AddComponent<CubismMouthController>();
			}
			cubismMouthController.BlendMode = BCECNHDJHND.Override;
			if (Directory.Exists(Path.GetDirectoryName(AssetPath) + "/motions"))
			{
				if (cubismModel.gameObject.GetComponent<CubismMotionController>() == null)
				{
					cubismModel.gameObject.AddComponent<CubismMotionController>();
				}
				if (cubismModel.gameObject.GetComponent<Live2DMotions>() == null)
				{
					cubismModel.gameObject.AddComponent<Live2DMotions>();
				}
			}
			cubismModel.transform.localScale = new Vector3(1300f, 1300f, 1f);
		}
		string physics3Json = Physics3Json;
		if (!string.IsNullOrEmpty(physics3Json))
		{
			CubismPhysics3Json cubismPhysics3Json = CubismPhysics3Json.BCBIAEHOEBD(physics3Json);
			CubismPhysicsController cubismPhysicsController = cubismModel.gameObject.GetComponent<CubismPhysicsController>();
			if (cubismPhysicsController == null)
			{
				cubismPhysicsController = cubismModel.gameObject.AddComponent<CubismPhysicsController>();
			}
			cubismPhysicsController.NPDMGKJOMDO(cubismPhysics3Json.CDOJCNODCDD());
		}
		string userData3Json = UserData3Json;
		if (!string.IsNullOrEmpty(userData3Json))
		{
			CubismUserDataBody[] array5 = CubismUserData3Json.BCBIAEHOEBD(userData3Json).IDEIMKGKBPB(JBJGDKAALMH.ArtMesh);
			for (int num2 = 0; num2 < array2.Length; num2++)
			{
				int num3 = CBBFNGNBNBI(array5, array2[num2].BJHIGAPDGBP);
				if (num3 >= 0)
				{
					CubismUserDataTag cubismUserDataTag = array2[num2].gameObject.GetComponent<CubismUserDataTag>();
					if (cubismUserDataTag == null)
					{
						cubismUserDataTag = array2[num2].gameObject.AddComponent<CubismUserDataTag>();
					}
					cubismUserDataTag.NPDMGKJOMDO(array5[num3]);
				}
			}
		}
		if (cubismModel.gameObject.GetComponent<Animator>() == null)
		{
			cubismModel.gameObject.AddComponent<Animator>();
		}
		cubismModel.CFLKNLHFMAK();
		return cubismModel;
	}
}
