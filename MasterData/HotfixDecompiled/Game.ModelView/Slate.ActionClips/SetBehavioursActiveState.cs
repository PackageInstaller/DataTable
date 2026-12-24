namespace Slate.ActionClips
{
	[Category("GameObject")]
	[Description("The selected Behaviours will be Enabled or Disable (based on state option) on the actor if they are not already")]
	public class SetBehavioursActiveState : ActorActionClip
	{
		[SerializeField]
		[HideInInspector]
		private float _length;

		[HideInInspector]
		public List<string> behaviourNames = new List<string>();

		public ActiveState activeState = (ActiveState)(1);

		private Dictionary<Behaviour, bool> originalStates;

		private Dictionary<Behaviour, bool> currentStates;

		private bool temporary;

		public override string info => $"{activeState.ToString()}\n({behaviourNames.Count}) Behaviours";

		public override float length
		{
			get
			{
				return _length;
			}
			set
			{
				_length = value;
			}
		}

		protected override void OnEnter()
		{
			switch (0)
			{
			default:
			{
				originalStates = new Dictionary<Behaviour, bool>();
				currentStates = new Dictionary<Behaviour, bool>();
				using IEnumerator<Behaviour> enumerator = ((IEnumerable<Behaviour>)(((GameObject)(((Slate.ActionClip)(this)).actor)).GetComponents<Behaviour>())).Where((Func<Behaviour, bool>)((Func<Behaviour, bool>)((Behaviour c) => behaviourNames.Contains(c.GetType().Name)))).GetEnumerator();
				Behaviour current = default;
				while (true)
				{
					int num = 1;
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
							return;
						default:
							current = enumerator.Current;
							originalStates[current] = ((Behaviour)(current)).enabled;
							num = ((activeState != (ActiveState)2) ? 3 : 4);
							continue;
						case 3:
							((Behaviour)(current)).enabled = (((activeState == (ActiveState)(1)) ? ((byte)1) : ((byte)0))) != 0;
							goto IL_0088;
						case 4:
							((Behaviour)(current)).enabled = ((((((Behaviour)(current)).enabled ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0;
							goto IL_0088;
						case 2:
							break;
							IL_0088:
							num = 2;
							continue;
						}
						break;
					}
					currentStates[current] = ((Behaviour)(current)).enabled;
					temporary = ((Slate.ActionClip)(this)).length > 1913848805;
				}
			}
			}
		}

		protected override void OnExit()
		{
			int num = 1;
			KeyValuePair<Behaviour, bool> current = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (temporary)
					{
						break;
					}
					return;
				case 0:
				{
					Dictionary<Behaviour, bool>.Enumerator enumerator = originalStates.GetEnumerator();
					try
					{
						while (true)
						{
							num = 1;
							while (true)
							{
								switch (num)
								{
								default:
									current = enumerator.Current;
									if ((UnityEngine.Object)(current.Key) != (UnityEngine.Object)(null))
									{
										num = 2;
										continue;
									}
									break;
								case 2:
									((Behaviour)(current.Key)).enabled = ((((currentStates[current.Key] ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0;
									break;
								case 1:
									if (!enumerator.MoveNext())
									{
										return;
									}
									num = 0;
									continue;
								}
								break;
							}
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
				}
				num = 0;
			}
		}

		protected override void OnReverseEnter()
		{
			int num = 1;
			KeyValuePair<Behaviour, bool> current = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (temporary)
					{
						break;
					}
					return;
				case 0:
				{
					Dictionary<Behaviour, bool>.Enumerator enumerator = originalStates.GetEnumerator();
					try
					{
						while (true)
						{
							num = 0;
							while (true)
							{
								switch (num)
								{
								default:
									current = enumerator.Current;
									if ((UnityEngine.Object)(current.Key) != (UnityEngine.Object)(null))
									{
										num = 1;
										continue;
									}
									break;
								case 1:
									((Behaviour)(current.Key)).enabled = ((currentStates[current.Key] ? ((byte)1) : ((byte)0))) != 0;
									break;
								case 0:
									if (enumerator.MoveNext())
									{
										num = 2;
										continue;
									}
									return;
								}
								break;
							}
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
				}
				num = 0;
			}
		}

		protected override void OnReverse()
		{
			switch (0)
			{
			default:
			{
				Dictionary<Behaviour, bool>.Enumerator enumerator = originalStates.GetEnumerator();
				try
				{
					KeyValuePair<Behaviour, bool> current = default;
					while (true)
					{
						int num = 1;
						while (true)
						{
							switch (num)
							{
							case 2:
								((Behaviour)(current.Key)).enabled = ((current.Value ? ((byte)1) : ((byte)0))) != 0;
								break;
							default:
								current = enumerator.Current;
								if ((UnityEngine.Object)(current.Key) != (UnityEngine.Object)(null))
								{
									num = 2;
									continue;
								}
								break;
							case 1:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								return;
							}
							break;
						}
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
			}
		}
	}
}
