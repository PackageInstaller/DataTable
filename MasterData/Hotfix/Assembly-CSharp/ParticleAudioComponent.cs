using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class ParticleAudioComponent : MonoBehaviour
{
	[Serializable]
	public class ParticleAudioData
	{
		public ParticleSystem particleSystem;

		public int audioId;

		public float delay;

		public ParticleAudioData()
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
	}

	public class HGFOELBCHOD
	{
		public ParticleAudioData KFLOCINDAAA;

		public GameObject CELFFGEOFKA;

		public ParticleSystem.Particle[] JHCBBHFNIHJ;

		public HGFOELBCHOD()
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
	}

	public class JHIIAAFKLGN
	{
		public float LDFDKFBCNIF;

		public int CFOJAGIBLJB;

		public GameObject IMJEPJKHLDA;

		public JHIIAAFKLGN()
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
	}

	[CompilerGenerated]
	private sealed class GLFBBICEOKM : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ParticleAudioComponent _003C_003E4__this;

		private int _003Ci_003E5__2;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0004: Stack underflow*/ < /*Error near IL_0004: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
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
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0004: Stack underflow*/ < /*Error near IL_0004: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public GLFBBICEOKM(int _003C_003E1__state)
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
			ParticleAudioComponent particleAudioComponent = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003Ci_003E5__2 = 0;
				break;
			case 1:
				_003C_003E1__state = -1;
				CGBMGEDJEOK.GIHGGCIHBLK(particleAudioComponent.EGJJENLPIDK.get_Item(_003Ci_003E5__2).CFOJAGIBLJB, particleAudioComponent.EGJJENLPIDK.get_Item(_003Ci_003E5__2).IMJEPJKHLDA);
				_003Ci_003E5__2++;
				break;
			}
			if (_003Ci_003E5__2 < particleAudioComponent.EGJJENLPIDK.Count)
			{
				_003C_003E2__current = new WaitForSeconds(particleAudioComponent.EGJJENLPIDK.get_Item(_003Ci_003E5__2).LDFDKFBCNIF);
				_003C_003E1__state = 1;
				return true;
			}
			return false;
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

	public ParticleAudioData[] audioDataArr;

	private HGFOELBCHOD[] IPFNIAGBBCE;

	private List<JHIIAAFKLGN> EGJJENLPIDK = new List<JHIIAAFKLGN>();

	private bool HBEMINHNHFF;

	[IteratorStateMachine(typeof(GLFBBICEOKM))]
	private IEnumerator CGBOABDPBHI()
	{
		//yield-return decompiler failed: Could not find currentField
		return new GLFBBICEOKM(0)
		{
			_003C_003E4__this = this
		};
	}

	private void Update()
	{
		if (IPFNIAGBBCE == null)
		{
			return;
		}
		HGFOELBCHOD[] iPFNIAGBBCE = IPFNIAGBBCE;
		foreach (HGFOELBCHOD hGFOELBCHOD in iPFNIAGBBCE)
		{
			if (!(hGFOELBCHOD?.CELFFGEOFKA != null) || !(hGFOELBCHOD.KFLOCINDAAA?.particleSystem != null))
			{
				continue;
			}
			ParticleSystem particleSystem = hGFOELBCHOD.KFLOCINDAAA.particleSystem;
			if (particleSystem.GetParticles(hGFOELBCHOD.JHCBBHFNIHJ) <= 0)
			{
				continue;
			}
			GameObject cELFFGEOFKA = hGFOELBCHOD.CELFFGEOFKA;
			Vector3 position = hGFOELBCHOD.JHCBBHFNIHJ[0].position;
			switch (particleSystem.main.simulationSpace)
			{
			case ParticleSystemSimulationSpace.Local:
				cELFFGEOFKA.transform.position = particleSystem.transform.TransformPoint(position);
				break;
			case ParticleSystemSimulationSpace.World:
				cELFFGEOFKA.transform.position = position;
				break;
			case ParticleSystemSimulationSpace.Custom:
			{
				Transform customSimulationSpace = particleSystem.main.customSimulationSpace;
				if (customSimulationSpace != null)
				{
					cELFFGEOFKA.transform.position = customSimulationSpace.TransformPoint(position);
				}
				else
				{
					cELFFGEOFKA.transform.position = particleSystem.transform.TransformPoint(position);
				}
				break;
			}
			}
		}
	}

	public void PADJHECFOCO()
	{
		NKNEIOMHCII();
		EGJJENLPIDK.Clear();
		bool flag = false;
		HGFOELBCHOD[] iPFNIAGBBCE = IPFNIAGBBCE;
		foreach (HGFOELBCHOD hGFOELBCHOD in iPFNIAGBBCE)
		{
			ParticleAudioData kFLOCINDAAA = hGFOELBCHOD.KFLOCINDAAA;
			if (kFLOCINDAAA != null && kFLOCINDAAA.audioId > 0)
			{
				if (kFLOCINDAAA.delay > 0f)
				{
					flag = true;
					EGJJENLPIDK.Add(new JHIIAAFKLGN
					{
						LDFDKFBCNIF = kFLOCINDAAA.delay,
						CFOJAGIBLJB = kFLOCINDAAA.audioId,
						IMJEPJKHLDA = hGFOELBCHOD.CELFFGEOFKA
					});
				}
				else
				{
					CGBMGEDJEOK.GIHGGCIHBLK(kFLOCINDAAA.audioId, hGFOELBCHOD.CELFFGEOFKA);
				}
			}
		}
		if (flag)
		{
			AHJJIEDEOOA();
		}
	}

	private void NKNEIOMHCII()
	{
		if (HBEMINHNHFF)
		{
			return;
		}
		HBEMINHNHFF = true;
		ParticleAudioData[] array = audioDataArr;
		if (array == null || array.Length == 0)
		{
			return;
		}
		IPFNIAGBBCE = new HGFOELBCHOD[audioDataArr.Length];
		for (int i = 0; i < audioDataArr.Length; i++)
		{
			ParticleAudioData particleAudioData = audioDataArr[i];
			if (particleAudioData != null && particleAudioData.particleSystem != null)
			{
				ParticleSystem.Particle[] jHCBBHFNIHJ = new ParticleSystem.Particle[particleAudioData.particleSystem.main.maxParticles];
				GameObject gameObject = new GameObject(particleAudioData.particleSystem.name + "_audio");
				gameObject.transform.parent = transform;
				gameObject.transform.position = Vector3.zero;
				gameObject.transform.eulerAngles = Vector3.zero;
				HGFOELBCHOD hGFOELBCHOD = new HGFOELBCHOD
				{
					KFLOCINDAAA = particleAudioData,
					CELFFGEOFKA = gameObject,
					JHCBBHFNIHJ = jHCBBHFNIHJ
				};
				IPFNIAGBBCE[i] = hGFOELBCHOD;
			}
		}
	}

	private void OnDestroy()
	{
	}

	private void AHJJIEDEOOA()
	{
		EGJJENLPIDK.Sort((JHIIAAFKLGN a, JHIIAAFKLGN b) => (!(a.LDFDKFBCNIF < b.LDFDKFBCNIF)) ? 1 : (-1));
		for (int num = EGJJENLPIDK.Count - 1; num > 0; num--)
		{
			EGJJENLPIDK.get_Item(num).LDFDKFBCNIF -= EGJJENLPIDK.get_Item(num - 1).LDFDKFBCNIF;
		}
		StartCoroutine(CGBOABDPBHI());
	}
}
