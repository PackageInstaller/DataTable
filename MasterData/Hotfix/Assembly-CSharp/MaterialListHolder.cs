using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class MaterialListHolder : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class ONOJFMLBIOF : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public MaterialListHolder _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0006: Stack underflow*/ > (int)(uint)checked((sbyte)/*Error near IL_0003: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0006: Stack underflow*/ > (int)(uint)checked((sbyte)/*Error near IL_0003: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public ONOJFMLBIOF(int _003C_003E1__state)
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
			MaterialListHolder materialListHolder = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				_003C_003E2__current = null;
				_003C_003E1__state = 2;
				return true;
			case 2:
				_003C_003E1__state = -1;
				if (materialListHolder.DMODLJBGOOL == 0)
				{
					materialListHolder.APNGOKOPEDD(CEIAJEDOMGL: true);
				}
				materialListHolder.PADIMKGOGKO = null;
				return false;
			}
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

	public List<Material> materials = new List<Material>();

	private int DMODLJBGOOL;

	private Coroutine PADIMKGOGKO;

	public void CIEECAOIDGC()
	{
		DMODLJBGOOL--;
		if (DMODLJBGOOL <= 0)
		{
			DMODLJBGOOL = 0;
			if (PADIMKGOGKO != null)
			{
				StopCoroutine(PADIMKGOGKO);
			}
			PADIMKGOGKO = StartCoroutine(EMLEJNFJJNP());
		}
	}

	public void HFMBHHHPKMM()
	{
		DMODLJBGOOL++;
		if (PADIMKGOGKO != null)
		{
			StopCoroutine(PADIMKGOGKO);
			PADIMKGOGKO = null;
		}
	}

	public void MFODKMLNLDD()
	{
		materials?.Clear();
	}

	private void OnDestroy()
	{
		foreach (Material material in materials)
		{
			if (material != null)
			{
				UnityEngine.Object.Destroy(material);
			}
		}
	}

	public void ELKABBELELG(Renderer[] AJIMMKEHFMD, List<Renderer> FFOILDLIKFK = null)
	{
		if (materials == null)
		{
			materials = new List<Material>();
		}
		else
		{
			materials.Clear();
		}
		if (AJIMMKEHFMD == null || AJIMMKEHFMD.Length == 0)
		{
			return;
		}
		for (int i = 0; i < AJIMMKEHFMD.Length; i++)
		{
			if (FFOILDLIKFK != null && FFOILDLIKFK.Contains(AJIMMKEHFMD[i]))
			{
				continue;
			}
			if (Application.isPlaying)
			{
				Material[] array = AJIMMKEHFMD[i].materials;
				foreach (Material item in array)
				{
					materials.Add(item);
				}
			}
			else
			{
				materials.AddRange(AJIMMKEHFMD[i].sharedMaterials);
			}
		}
	}

	public List<Material> AKOHOFKKEBJ()
	{
		Renderer[] componentsInChildren = GetComponentsInChildren<Renderer>(includeInactive: true);
		ELKABBELELG(componentsInChildren);
		return materials;
	}

	public void APNGOKOPEDD(bool CEIAJEDOMGL = false)
	{
		foreach (Material material in materials)
		{
			if (!(material == null) && CEIAJEDOMGL)
			{
				material.DisableKeyword(GGHGJJOLADO.OOLJLHPGDKP);
				material.SetFloat(POFNDIAEJJE.FGMHEIFFEDB, 0f);
				material.SetFloat(POFNDIAEJJE.NJGNPBBNPDO, 0f);
				material.SetFloat(POFNDIAEJJE.PBCGBEPMLKH, 0f);
				material.SetFloat(POFNDIAEJJE.OOOLKBJFAJF, 0f);
				material.SetFloat(POFNDIAEJJE.DDJLJGFCKFO, 0f);
			}
		}
	}

	[IteratorStateMachine(typeof(ONOJFMLBIOF))]
	private IEnumerator EMLEJNFJJNP()
	{
		//yield-return decompiler failed: Could not find currentField
		return new ONOJFMLBIOF(0)
		{
			_003C_003E4__this = this
		};
	}

	public void ELKABBELELG(List<Renderer> AJIMMKEHFMD, List<Renderer> FFOILDLIKFK = null)
	{
		if (materials == null)
		{
			materials = new List<Material>();
		}
		else
		{
			materials.Clear();
		}
		if (AJIMMKEHFMD == null || AJIMMKEHFMD.Count == 0)
		{
			return;
		}
		for (int i = 0; i < AJIMMKEHFMD.Count; i++)
		{
			if (FFOILDLIKFK != null && FFOILDLIKFK.Contains(AJIMMKEHFMD.get_Item(i)))
			{
				continue;
			}
			if (Application.isPlaying)
			{
				Material[] array = AJIMMKEHFMD.get_Item(i).materials;
				foreach (Material item in array)
				{
					materials.Add(item);
				}
			}
			else
			{
				materials.AddRange(AJIMMKEHFMD.get_Item(i).sharedMaterials);
			}
		}
	}
}
