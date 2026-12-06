using System.Collections.Generic;
using Spine;
using UnityEngine;

[AddComponentMenu("GFSpine/GFSpine动作特效")]
public class GFSpineParticle : MonoBehaviour
{
	[SerializeField]
	private GFSpineAnimParticleData[] _animWithParticleObjs;

	private Dictionary<string, GFSpineAnimParticleData> JJNCKOJKNAP;

	private GameObject MOMCCBLEJLG;

	private Transform LMILABEGBNE;

	private void Awake()
	{
		if (_animWithParticleObjs != null)
		{
			JJNCKOJKNAP = new Dictionary<string, GFSpineAnimParticleData>();
			for (int i = 0; i < _animWithParticleObjs.Length; i++)
			{
				GFSpineAnimParticleData gFSpineAnimParticleData = _animWithParticleObjs[i];
				JJNCKOJKNAP.Add(gFSpineAnimParticleData.AnimName, gFSpineAnimParticleData);
			}
			LMILABEGBNE = transform.Find("SkeletonUtility-SkeletonRoot/root");
			if (null == LMILABEGBNE)
			{
				LMILABEGBNE = transform.Find("SkeletonUtility-SkeletonRoot/Root");
			}
		}
	}

	public void CBHKEHBLAAN(string EFGBOBEHCGC)
	{
		if (JJNCKOJKNAP.ContainsKey(EFGBOBEHCGC))
		{
			if (null != MOMCCBLEJLG)
			{
				Object.Destroy(MOMCCBLEJLG);
			}
			if (!(null == JJNCKOJKNAP.get_Item(EFGBOBEHCGC).ParticleObj))
			{
				(MOMCCBLEJLG = Object.Instantiate(JJNCKOJKNAP.get_Item(EFGBOBEHCGC).ParticleObj, LMILABEGBNE, worldPositionStays: false)).GGIKAPJFCNL<AutoDestroyParticle>();
			}
		}
	}

	private void Reset()
	{
		NFHBFHNAHIK();
	}

	public void NFHBFHNAHIK()
	{
		IGFSpine component = gameObject.GetComponent<IGFSpine>();
		if (!(component == null))
		{
			Spine.Animation[] items = component.PGDLEPENCMN.Data.SkeletonData.Animations.Items;
			_animWithParticleObjs = new GFSpineAnimParticleData[items.Length];
			for (int i = 0; i < items.Length; i++)
			{
				Spine.Animation animation = items[i];
				_animWithParticleObjs[i] = new GFSpineAnimParticleData(animation.Name, null);
			}
		}
	}

	public GFSpineParticle()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}
}
