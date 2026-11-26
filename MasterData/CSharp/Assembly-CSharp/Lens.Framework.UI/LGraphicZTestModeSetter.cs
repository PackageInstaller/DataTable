using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

namespace Lens.Framework.UI;

public class LGraphicZTestModeSetter : LGraphicMaterialSetterBase
{
	private class MatEntry : IClass
	{
		public Material baseMat;

		public Material customMat;

		public int count;

		public CompareFunction zTestMode;

		uint IClass.objIndex { get; set; }

		int IClass.version { get; set; }

		void IClass.OnReset()
		{
			baseMat = null;
			customMat = null;
			count = 0;
		}
	}

	[SerializeField]
	private CompareFunction m_ZTestMode = CompareFunction.Always;

	private static List<MatEntry> m_List = new List<MatEntry>();

	public CompareFunction ZTestMode
	{
		get
		{
			return m_ZTestMode;
		}
		set
		{
			if (m_ZTestMode != value)
			{
				m_ZTestMode = value;
				SetMaterialDirty();
			}
		}
	}

	private void RefreshGraphicZTask(Graphic graphic)
	{
		graphic.material = AddMat(graphic.material, m_ZTestMode);
	}

	public override Material CreateModifiedMaterial(Material baseMaterial)
	{
		if (m_ZTestMode == CompareFunction.Always)
		{
			return baseMaterial;
		}
		return AddMat(baseMaterial, m_ZTestMode);
	}

	public override void ReleaseModifiedMaterial(Material baseMaterial)
	{
		RemoveMat(baseMaterial);
	}

	private static Material AddMat(Material baseMat, CompareFunction zTestMode)
	{
		int count = m_List.Count;
		for (int i = 0; i < count; i++)
		{
			MatEntry matEntry = m_List.get_Item(i);
			if (matEntry.baseMat == baseMat && matEntry.zTestMode == zTestMode)
			{
				matEntry.count++;
				return matEntry.customMat;
			}
		}
		MatEntry matEntry2 = ClassManager.Get<MatEntry>();
		matEntry2.count = 1;
		matEntry2.baseMat = baseMat;
		matEntry2.customMat = AssetManager.Instance.NewMaterial("LGraphicZTestModeSetter", baseMat);
		matEntry2.zTestMode = zTestMode;
		matEntry2.customMat.name = $"ZTestMode {zTestMode}, {baseMat.name}";
		matEntry2.customMat.SetFloat(ShaderUtilities.ShaderTag_ZTestMode, (float)zTestMode);
		m_List.Add(matEntry2);
		return matEntry2.customMat;
	}

	private static void RemoveMat(Material customMat)
	{
		int count = m_List.Count;
		for (int i = 0; i < count; i++)
		{
			MatEntry matEntry = m_List.get_Item(i);
			if (matEntry.customMat == customMat && --matEntry.count == 0)
			{
				AssetManager.Instance.DestroyNewAsset(ref matEntry.customMat);
				matEntry.baseMat = null;
				m_List.RemoveAt(i);
				ClassManager.Free(matEntry);
				break;
			}
		}
	}
}
