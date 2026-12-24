namespace VGame.YIUI
{
	[DisallowMultipleComponent]
	public class JumpTextAreaMgr : UIBehaviour
	{
		[NonSerialized]
		public RectTransform m_CanvasRectTransform;

		public List<JumpTextArea> areas = new List<JumpTextArea>();

		public Vector3[] ScreenCorners = new Vector3[4];

		protected override void Awake()
		{
			int num = 3;
			Canvas canvas = default;
			while (true)
			{
				switch (num)
				{
				default:
					((UIBehaviour)(this)).Awake();
					if ((UnityEngine.Object)(m_CanvasRectTransform) == (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					goto IL_001e;
				case 1:
					canvas = ((UnityEngine.Component)(((UnityEngine.Component)(this)).transform)).GetComponentInParent<Canvas>((((UnityEngine.Object)(((UnityEngine.Component)(this)).gameObject) ? ((byte)1) : ((byte)0))) != 0);
					if ((UnityEngine.Object)(canvas) != (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_001e;
				case 0:
					m_CanvasRectTransform = ((UnityEngine.Component)(canvas)).transform as RectTransform;
					goto IL_001e;
				case 2:
					{
						List<JumpTextArea>.Enumerator enumerator = areas.GetEnumerator();
						try
						{
							while (true)
							{
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (enumerator.MoveNext())
										{
											num = 1;
											continue;
										}
										return;
									}
									break;
								}
								enumerator.Current.mgr = this;
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
					}
					IL_001e:
					num = 2;
					break;
				}
			}
		}

		public void FreshCanvasRect()
		{
			Canvas canvas = default;
						goto __obf_state_10_default;
			__obf_state_10_3:
				canvas = ((UnityEngine.Component)(((UnityEngine.Component)(this)).transform)).GetComponentInParent<Canvas>((((UnityEngine.Object)(((UnityEngine.Component)(this)).gameObject) ? ((byte)1) : ((byte)0))) != 0);
				if ((UnityEngine.Object)(canvas) != (UnityEngine.Object)(null))
				{
					goto __obf_state_10_4;
				}
				goto IL_0075;
			__obf_state_10_0:
				((RectTransform)(m_CanvasRectTransform)).GetLocalCorners((ScreenCorners));
				return;
			__obf_state_10_4:
				m_CanvasRectTransform = ((UnityEngine.Component)(canvas)).transform as RectTransform;
				goto IL_0075;
			__obf_state_10_default:
				if ((UnityEngine.Object)(m_CanvasRectTransform) == (UnityEngine.Object)(null))
				{
					goto __obf_state_10_3;
				}
				goto IL_0075;
			__obf_state_10_1:
				{
					if ((UnityEngine.Object)(m_CanvasRectTransform) != (UnityEngine.Object)(null))
					{
						goto __obf_state_10_0;
					}
					return;
				}
			IL_0075:
				goto __obf_state_10_1;


		}

		public void RegisterArea(JumpTextArea area)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!areas.Contains(area))
					{
						break;
					}
					return;
				case 1:
					area.mgr = this;
					areas.Add(area);
					((JumpTextArea)(area)).SetPos();
					return;
				}
				num = 1;
			}
		}

		public void UnRegisterArea(JumpTextArea area)
		{
			areas.Remove(area);
			area.mgr = null;
		}
	}
}
