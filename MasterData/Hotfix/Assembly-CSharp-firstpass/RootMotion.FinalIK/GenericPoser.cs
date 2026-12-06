using System;
using UnityEngine;

namespace RootMotion.FinalIK;

public class GenericPoser : Poser
{
	[Serializable]
	public class Map
	{
		public Transform bone;

		public Transform target;

		private Vector3 defaultLocalPosition;

		private Quaternion defaultLocalRotation;

		public void POABCKDIHED()
		{
			defaultLocalPosition = bone.localPosition;
			defaultLocalRotation = bone.localRotation;
		}

		public void Update(float ABAAAJFMLCG, float MKDCFDLFEEM)
		{
			bone.localRotation = Quaternion.Lerp(bone.localRotation, target.localRotation, ABAAAJFMLCG);
			bone.localPosition = Vector3.Lerp(bone.localPosition, target.localPosition, MKDCFDLFEEM);
		}

		public Map(Transform AJLOLMHNIPN, Transform IEELGIJIDAL)
		{
			bone = AJLOLMHNIPN;
			target = IEELGIJIDAL;
			POABCKDIHED();
		}

		public void KLCJMLOLBAG()
		{
			bone.localPosition = defaultLocalPosition;
			bone.localRotation = defaultLocalRotation;
		}
	}

	public Map[] maps;

	protected override void DFKMFAHCEEL()
	{
		if (!(weight <= 0f) && (!(localPositionWeight <= 0f) || !(localRotationWeight <= 0f)) && !(poseRoot == null))
		{
			float aBAAAJFMLCG = localRotationWeight * weight;
			float mKDCFDLFEEM = localPositionWeight * weight;
			for (int i = 0; i < maps.Length; i++)
			{
				maps[i].Update(aBAAAJFMLCG, mKDCFDLFEEM);
			}
		}
	}

	protected override void KHOLNMILCLH()
	{
		for (int i = 0; i < maps.Length; i++)
		{
			maps[i].KLCJMLOLBAG();
		}
	}

	private void POABCKDIHED()
	{
		for (int i = 0; i < maps.Length; i++)
		{
			maps[i].POABCKDIHED();
		}
	}

	protected override void MNDDLLLELFL()
	{
		POABCKDIHED();
	}

	private Transform LCLKNBLEBHF(string HKFEJFNDNHB, Transform[] GNCIPBELLEF)
	{
		for (int i = 0; i < GNCIPBELLEF.Length; i++)
		{
			if (GNCIPBELLEF[i].name == HKFEJFNDNHB)
			{
				return GNCIPBELLEF[i];
			}
		}
		return null;
	}

	public override void FNLPLBONOIB()
	{
		if (poseRoot == null)
		{
			maps = new Map[0];
			return;
		}
		maps = new Map[0];
		Transform[] componentsInChildren = base.transform.GetComponentsInChildren<Transform>();
		Transform[] componentsInChildren2 = poseRoot.GetComponentsInChildren<Transform>();
		for (int i = 1; i < componentsInChildren.Length; i++)
		{
			Transform transform = LCLKNBLEBHF(componentsInChildren[i].name, componentsInChildren2);
			if (transform != null)
			{
				Array.Resize(ref maps, maps.Length + 1);
				maps[maps.Length - 1] = new Map(componentsInChildren[i], transform);
			}
		}
		POABCKDIHED();
	}

	public GenericPoser()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xAF*/;
	}
}
