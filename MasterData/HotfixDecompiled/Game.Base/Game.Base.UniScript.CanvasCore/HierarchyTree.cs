namespace Game.Base.UniScript.CanvasCore
{
	public class HierarchyTree
	{
		public class Element
		{
			[CompilerGenerated]
			private sealed class <GetAllChildrenReferencesOfType>d__15<T> : IEnumerable<T>, IEnumerable, IEnumerator<T>, IEnumerator, IDisposable
			{
				private int <>1__state;

				private T <>2__current;

				private int <>l__initialThreadId;

				public Element <>4__this;

				private int <i>5__2;

				private Element <element>5__3;

				private IEnumerator<T> <>7__wrap3;

				T IEnumerator<T>.Current
				{
					[DebuggerHidden]
					get
					{
						return <>2__current;
					}
				}

				object IEnumerator.Current
				{
					[DebuggerHidden]
					get
					{
						return <>2__current;
					}
				}

				[DebuggerHidden]
				public <GetAllChildrenReferencesOfType>d__15(int <>1__state)
				{
					this.<>1__state = <>1__state;
					<>l__initialThreadId = Environment.CurrentManagedThreadId;
				}

				[DebuggerHidden]
				void IDisposable.Dispose()
				{
					int num = <>1__state;
					if (num == -3 || num == 2)
					{
						try
						{
						}
						finally
						{
							<>m__Finally1();
						}
					}
				}

				private bool MoveNext()
				{
					try
					{
						int num = <>1__state;
						Element element = <>4__this;
						int num2;
						switch (num)
						{
						default:
							return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						case 0:
							<>1__state = -1;
							if (element._children == null)
							{
								return (byte)(0) != 0;
							}
							<i>5__2 = 0;
							goto IL_0189;
						case 1:
							<>1__state = -1;
							goto IL_00e9;
						case 2:
							{
								<>1__state = -3;
								goto IL_014c;
							}
							IL_014c:
							if (<>7__wrap3.MoveNext())
							{
								T current = <>7__wrap3.Current;
								<>2__current = current;
								<>1__state = 2;
								return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							}
							<>m__Finally1();
							<>7__wrap3 = null;
							<element>5__3 = null;
							num2 = <i>5__2;
							<i>5__2 = num2 + (1);
							goto IL_0189;
							IL_0189:
							if (<i>5__2 < element._children.Count)
							{
								<element>5__3 = element._children[<i>5__2];
								if (<element>5__3._reference is T)
								{
									<>2__current = (T)<element>5__3._reference;
									<>1__state = 1;
									return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								}
								goto IL_00e9;
							}
							return (byte)(0) != 0;
							IL_00e9:
							<>7__wrap3 = <element>5__3.GetAllChildrenReferencesOfType<T>().GetEnumerator();
							<>1__state = -3;
							goto IL_014c;
						}
					}
					catch
					{
						//try-fault
						((IDisposable)this).Dispose();
						throw;
					}
				}

				bool IEnumerator.MoveNext()
				{
					//ILSpy generated this explicit interface implementation from .override directive in MoveNext
					return this.MoveNext();
				}

				private void <>m__Finally1()
				{
					<>1__state = -1;
					if (<>7__wrap3 != null)
					{
						<>7__wrap3.Dispose();
					}
				}

				[DebuggerHidden]
				void IEnumerator.Reset()
				{
					throw new NotSupportedException();
				}

				[DebuggerHidden]
				IEnumerator<T> IEnumerable<T>.GetEnumerator()
				{
					<GetAllChildrenReferencesOfType>d__15<T> result;
					if (<>1__state == -2 && <>l__initialThreadId == Environment.CurrentManagedThreadId)
					{
						<>1__state = ExprUtility.Multiply((-1691519837), (0));
						result = this;
					}
					else
					{
						result = new <GetAllChildrenReferencesOfType>d__15<T>(0)
						{
							<>4__this = <>4__this
						};
					}
					return result;
				}

				[DebuggerHidden]
				IEnumerator IEnumerable.GetEnumerator()
				{
					return ((IEnumerable<T>)this).GetEnumerator();
				}
			}

			private object _reference;

			private Element _parent;

			private List<Element> _children;

			public object reference => _reference;

			public Element parent => _parent;

			public IEnumerable<Element> children => _children;

			public Element(object reference)
			{
				_reference = reference;
			}

			public Element AddChild(Element child)
			{
				int num;
				if (TraceRt.On)
				{
					num = 7;
					goto IL_000b;
				}
				goto IL_0099;
				IL_0099:
				num = 0;
				goto IL_000b;
				IL_000b:
				List<Element> list = default;
				Element element = default;
				List<Element> list2 = default;
				Element element6 = default;
				Element element5 = default;
				Element element3 = default;
				while (true)
				{
					List<Element> list3;
					Element element7;
					Element element8;
					List<Element> list4;
					Element element2;
					Element element4;
					switch (num)
					{
					case 9:
						list3 = list;
						element7 = element;
						TraceRt.WS((297983948));
						goto IL_0180;
					case 8:
						element8 = this;
						list4 = new List<Element>();
						if (TraceRt.On)
						{
							list2 = list4;
							element6 = element8;
							num = 4;
							continue;
						}
						goto IL_0148;
					case 4:
						element8 = element6;
						list4 = list2;
						TraceRt.WO((list4), (1154240));
						goto IL_0148;
					case 5:
						element2 = child;
						element4 = this;
						if (TraceRt.On)
						{
							element5 = element4;
							element3 = element2;
							num = 3;
							continue;
						}
						goto IL_0163;
					case 0:
						if (_children == null)
						{
							num = 8;
							continue;
						}
						goto IL_008e;
					case 6:
						element3._parent = element5;
						list3 = _children;
						element7 = child;
						if (TraceRt.On)
						{
							element = element7;
							list = list3;
							num = 9;
							continue;
						}
						goto IL_0180;
					case 2:
						element6._children = list2;
						goto IL_008e;
					case 3:
						element2 = element3;
						element4 = element5;
						TraceRt.WO((element4), (222778901));
						goto IL_0163;
					case 1:
						{
							list.Add(element);
							return child;
						}
						IL_0180:
						element = element7;
						list = list3;
						num = 1;
						continue;
						IL_0148:
						list2 = list4;
						element6 = element8;
						num = 2;
						continue;
						IL_008e:
						num = 5;
						continue;
						IL_0163:
						element5 = element4;
						element3 = element2;
						num = 6;
						continue;
					}
					break;
				}
				TraceRt.E0((274749470));
				goto IL_0099;
			}

			public void RemoveChild(Element child)
			{
				int num;
				if (TraceRt.On)
				{
					num = 2;
					goto IL_0008;
				}
				goto IL_0075;
				IL_0075:
				num = 1;
				goto IL_0008;
				IL_0008:
				List<Element> list2 = default;
				Element element2 = default;
				while (true)
				{
					List<Element> list;
					Element element;
					switch (num)
					{
					case 0:
						list = list2;
						element = element2;
						TraceRt.WS((ExprUtility.Xor((786586854), (861108443))));
						goto IL_00b0;
					case 4:
						list2.Remove(element2);
						return;
					case 1:
						if (_children != null)
						{
							num = 3;
							continue;
						}
						return;
					case 3:
						{
							list = _children;
							element = child;
							if (TraceRt.On)
							{
								element2 = element;
								list2 = list;
								num = 0;
								continue;
							}
							goto IL_00b0;
						}
						IL_00b0:
						element2 = element;
						list2 = list;
						num = 4;
						continue;
					}
					break;
				}
				TraceRt.E0((427934457));
				goto IL_0075;
			}

			public Element GetRoot()
			{
				int num = 1;
				Element element = default;
				while (true)
				{
					element = num switch
					{
						0 => element._parent, 
						_ => _parent, 
					};
					if (element != null)
					{
						num = 0;
						continue;
					}
					break;
				}
				return element;
			}

			public Element FindReferenceElement(object target)
			{
				int num2 = default;
								goto __obf_state_192_default;
				__obf_state_192_default:
					if (_reference == target)
					{
						return this;
					}
					goto __obf_state_192_5;
				__obf_state_192_2:
					num2 += 1;
					goto IL_0079;
				__obf_state_192_3:
					if (num2 < _children.Count)
					{
						goto __obf_state_192_0;
					}
					return null;
				__obf_state_192_4:
					num2 = 0;
					goto IL_0079;
				__obf_state_192_5:
					if (_children != null)
					{
						goto __obf_state_192_4;
					}
					return null;
				__obf_state_192_0:
					{
						Element element = ((HierarchyTree.Element)(_children[num2])).FindReferenceElement((target));
						if (element == null)
						{
							goto __obf_state_192_2;
						}
						return element;
					}
				IL_0079:
					goto __obf_state_192_3;


			}

			public T GetFirstParentReferenceOfType<T>()
			{
				if (_reference is T)
				{
					return (T)_reference;
				}
				if (_parent == null)
				{
					return default;
				}
				return _parent.GetFirstParentReferenceOfType<T>();
			}

			[IteratorStateMachine(typeof(<GetAllChildrenReferencesOfType>d__15<>))]
			public IEnumerable<T> GetAllChildrenReferencesOfType<T>()
			{
				return new <GetAllChildrenReferencesOfType>d__15<T>(ExprUtility.Multiply((-996003215), (1729716958)))
				{
					<>4__this = this
				};
			}
		}
	}
}
