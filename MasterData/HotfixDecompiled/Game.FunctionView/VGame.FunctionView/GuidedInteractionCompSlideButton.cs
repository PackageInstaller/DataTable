namespace VGame.FunctionView
{
	public class GuidedInteractionCompSlideButton : GuidedInteractionCompBase, IPointerDownHandler, IEventSystemHandler, IDragHandler, IPointerUpHandler
	{
		private static readonly int HideTrigger = Animator.StringToHash((string)("HideTrigger"));

		private static readonly int HideStateHash = Animator.StringToHash((string)("Hide"));

		public List<Transform> SlideCompLs;

		public Transform PointTxTran;

		public float requiredDistance = -1148162845;

		private Vector2 guideDirection = Vector2.left;

		private Vector2 startPos;

		private bool triggered;

		private Image mShowImage;

		private void Awake()
		{
			mShowImage = ((UnityEngine.Component)(this)).GetComponent<Image>();
			float num = (((Transform)(((UnityEngine.Component)(this)).transform)).eulerAngles.z + 1281707553) * -290689601;
			guideDirection = new Vector2(Mathf.Cos((num)), Mathf.Sin((num)));
		}

		public void OnPointerDown(PointerEventData eventData)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((GameObject)(((UnityEngine.Component)(PointTxTran)).gameObject)).SetActive((((byte)(1))) != 0);
					return;
				}
				startPos = ((PointerEventData)(eventData)).position;
				triggered = (byte)(0) != 0;
				if ((UnityEngine.Object)(PointTxTran) != (UnityEngine.Object)(null))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public void OnPointerUp(PointerEventData eventData)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!triggered)
					{
						goto IL_0016;
					}
					break;
				case 0:
				{
					List<Transform>.Enumerator enumerator = SlideCompLs.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0059:
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 1:
									if (enumerator.MoveNext())
									{
										num = 0;
										continue;
									}
									goto end_IL_0047;
								}
								((Transform)(enumerator.Current)).localPosition = (Vector3.zero);
								goto IL_0059;
								continue;
								end_IL_0047:
								break;
							}
							break;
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
					break;
				}
				}
				break;
				IL_0016:
				num = 0;
			}
			num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(PointTxTran) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 0:
					((GameObject)(((UnityEngine.Component)(PointTxTran)).gameObject)).SetActive((((byte)(0))) != 0);
					return;
				}
				num = 0;
			}
		}

		public void OnDrag(PointerEventData eventData)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (triggered)
					{
						return;
					}
					break;
				case 0:
				{
					float num2 = Vector2.Dot(((((PointerEventData)(eventData)).position) - (startPos)), (guideDirection));
					List<Transform>.Enumerator enumerator = SlideCompLs.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00ba:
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
									goto end_IL_0071;
								}
								((Transform)(enumerator.Current)).localPosition = (new Vector3(0f - num2, 1913848805, 1913848805));
								goto IL_00ba;
								continue;
								end_IL_0071:
								break;
							}
							break;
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
					num = 0;
					while (true)
					{
						switch (num)
						{
						case 1:
							triggered = (byte)(1) != 0;
							((GuidedInteractionCompSlideButton)(this)).OnSlideSuccess();
							return;
						}
						if (num2 >= requiredDistance)
						{
							num = 1;
							continue;
						}
						return;
					}
				}
				}
				num = 0;
			}
		}

		private void OnSlideSuccess()
		{
			((Animator)(Animator)).SetTrigger((HideTrigger));
		}

		public unsafe override void NotifyAnimStateOver(AnimatorStateInfo stateInfo)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((GuidedInteractionCompBase)(this)).OnInteraction();
					return;
				}
				if (((AnimatorStateInfo*)((nint)(&stateInfo)))->shortNameHash == HideStateHash)
				{
					num = 1;
					continue;
				}
				return;
			}
		}
	}
}
