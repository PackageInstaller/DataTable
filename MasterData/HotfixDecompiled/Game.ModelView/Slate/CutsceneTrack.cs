namespace Slate
{
	public abstract class CutsceneTrack : MonoBehaviour, IDirectable
	{
		[SerializeField]
		private string _name;

		[SerializeField]
		private Color _color = Color.white;

		[SerializeField]
		[HideInInspector]
		private bool _active = true;

		[SerializeField]
		[HideInInspector]
		private bool _isLocked;

		[SerializeField]
		[HideInInspector]
		private List<ActionClip> _actionClips = new List<ActionClip>();

		public GameObject actor
		{
			get
			{
				if (((CutsceneTrack)(this)).parent == null)
				{
					return null;
				}
				return ((Slate.IDirectable)(((CutsceneTrack)(this)).parent)).actor;
			}
		}

		public new string name
		{
			get
			{
				if (!string.IsNullOrEmpty(_name))
				{
					return _name;
				}
				return GetType().Name;
			}
			set
			{
				if (_name != value)
				{
					_name = value;
					((UnityEngine.Object)(this)).name = (string)(value);
				}
			}
		}

		public Color color
		{
			get
			{
				if (!(_color.a > 0.1f))
				{
					return Color.white;
				}
				return _color;
			}
		}

		public List<ActionClip> clips
		{
			get
			{
				return _actionClips;
			}
			set
			{
				_actionClips = value;
			}
		}

		public virtual string info => string.Empty;

		IEnumerable<IDirectable> IDirectable.children => ((IEnumerable)(((CutsceneTrack)(this)).clips)).Cast<Slate.IDirectable>();

		public int layerOrder { get; private set; }

		public IDirector root
		{
			get
			{
				if (((CutsceneTrack)(this)).parent == null)
				{
					return null;
				}
				return ((Slate.IDirectable)(((CutsceneTrack)(this)).parent)).root;
			}
		}

		public IDirectable parent { get; private set; }

		public IDirector parentCutscene
		{
			get
			{
				if (((CutsceneTrack)(this)).parent == null)
				{
					return null;
				}
				return ((Slate.IDirectable)(((CutsceneTrack)(this)).parent)).parentCutscene;
			}
		}

		public virtual bool isCollapsed
		{
			get
			{
				if (((CutsceneTrack)(this)).parent == null)
				{
					return false;
				}
				return ((Slate.IDirectable)(((CutsceneTrack)(this)).parent)).isCollapsed;
			}
		}

		public virtual bool isActive
		{
			get
			{
				if (((CutsceneTrack)(this)).parent == null)
				{
					return false;
				}
				if (((Slate.IDirectable)(((CutsceneTrack)(this)).parent)).isActive)
				{
					return _active;
				}
				return false;
			}
			set
			{
				if (_active != value)
				{
					_active = value;
					if (((CutsceneTrack)(this)).root != null)
					{
						((Slate.IDirector)(((CutsceneTrack)(this)).root)).Validate();
					}
				}
			}
		}

		public virtual bool isTrackActive => _active;

		public bool isTagControlled
		{
			get
			{
				if (((CutsceneTrack)(this)).parent is ActorGroup actorGroup && !string.IsNullOrEmpty(((CutsceneGroup)(actorGroup)).Tag))
				{
					return !((Slate.IDirectable)(((CutsceneTrack)(this)).parent)).isActive;
				}
				return false;
			}
		}

		public virtual bool isLocked
		{
			get
			{
				if (((CutsceneTrack)(this)).parent == null)
				{
					return false;
				}
				if (!((Slate.IDirectable)(((CutsceneTrack)(this)).parent)).isLocked)
				{
					return _isLocked;
				}
				return true;
			}
			set
			{
				_isLocked = value;
			}
		}

		public virtual float startTime
		{
			get
			{
				if (((CutsceneTrack)(this)).parent == null)
				{
					return 0f;
				}
				return ((Slate.IDirectable)(((CutsceneTrack)(this)).parent)).startTime;
			}
			set
			{
			}
		}

		public virtual float endTime
		{
			get
			{
				if (((CutsceneTrack)(this)).parent == null)
				{
					return 0f;
				}
				return ((Slate.IDirectable)(((CutsceneTrack)(this)).parent)).endTime;
			}
			set
			{
			}
		}

		public virtual float blendIn
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public virtual float blendOut
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public bool canCrossBlend => false;

		public bool loop => false;

		bool IDirectable.Initialize()
		{
			return ((CutsceneTrack)(this)).OnInitialize();
		}

		void IDirectable.Enter()
		{
			((CutsceneTrack)(this)).OnEnter();
		}

		void IDirectable.Update(float time, float previousTime)
		{
			((CutsceneTrack)(this)).OnUpdate((time), (previousTime));
		}

		void IDirectable.Exit()
		{
			((CutsceneTrack)(this)).OnExit();
		}

		void IDirectable.ReverseEnter()
		{
			((CutsceneTrack)(this)).OnReverseEnter();
		}

		void IDirectable.Reverse()
		{
			((CutsceneTrack)(this)).OnReverse();
		}

		void IDirectable.RootEnabled()
		{
			((CutsceneTrack)(this)).OnRootEnabled();
		}

		void IDirectable.RootDisabled()
		{
			((CutsceneTrack)(this)).OnRootDisabled();
		}

		void IDirectable.RootUpdated(float time, float previousTime)
		{
			((CutsceneTrack)(this)).OnRootUpdated((time), (previousTime));
		}

		void IDirectable.RootDestroyed()
		{
			((CutsceneTrack)(this)).OnRootDestroyed();
		}

		void IDirectable.RootPreDisabled()
		{
			((CutsceneTrack)(this)).OnRootPreDisabled();
		}

		public void PostCreate(IDirectable parent)
		{
			((CutsceneTrack)(this)).parent = (Slate.IDirectable)(parent);
			((CutsceneTrack)(this)).OnCreate();
		}

		public void Validate(IDirector root, IDirectable parent, IDirector parentCutscene)
		{
			((CutsceneTrack)(this)).parent = (Slate.IDirectable)(parent);
			((CutsceneTrack)(this)).clips = (List<Slate.ActionClip>)(((IEnumerable<Slate.ActionClip>)(((IEnumerable<Slate.ActionClip>)(((UnityEngine.Component)(this)).GetComponents<Slate.ActionClip>())).OrderBy((Func<Slate.ActionClip, float>)((Func<ActionClip, float>)((ActionClip a) => ((Slate.ActionClip)(a)).startTime))))).ToList());
			((CutsceneTrack)(this)).layerOrder = (((IEnumerable<Slate.IDirectable>)(((IEnumerable<Slate.IDirectable>)(((IEnumerable<Slate.IDirectable>)(((Slate.IDirectable)(parent)).children)).Where((Func<Slate.IDirectable, bool>)((Func<IDirectable, bool>)((IDirectable t) => t.GetType() == GetType() && ((Slate.IDirectable)(t)).isActive))))).Reverse())).ToList().IndexOf(this));
			((CutsceneTrack)(this)).OnAfterValidate();
		}

		protected virtual void OnCreate()
		{
		}

		protected virtual void OnAfterValidate()
		{
		}

		protected virtual bool OnInitialize()
		{
			return true;
		}

		protected virtual void OnEnter()
		{
		}

		protected virtual void OnUpdate(float time, float previousTime)
		{
		}

		protected virtual void OnExit()
		{
		}

		protected virtual void OnReverseEnter()
		{
		}

		protected virtual void OnReverse()
		{
		}

		protected virtual void OnDrawGizmosSelected()
		{
		}

		protected virtual void OnSceneGUI()
		{
		}

		protected virtual void OnRootEnabled()
		{
		}

		protected virtual void OnRootDisabled()
		{
		}

		protected virtual void OnRootUpdated(float time, float previousTime)
		{
		}

		protected virtual void OnRootDestroyed()
		{
		}

		protected virtual void OnRootPreDisabled()
		{
		}

		public float GetTrackWeight()
		{
			return ((Slate.IDirectable)(this)).GetWeight((((Slate.IDirector)(((CutsceneTrack)(this)).root)).currentTime - ((CutsceneTrack)(this)).startTime), (((CutsceneTrack)(this)).blendIn), (((CutsceneTrack)(this)).blendOut));
		}

		public float GetTrackWeight(float time)
		{
			return ((Slate.IDirectable)(this)).GetWeight((time), (((CutsceneTrack)(this)).blendIn), (((CutsceneTrack)(this)).blendOut));
		}

		public float GetTrackWeight(float time, float blendInOut)
		{
			return ((Slate.IDirectable)(this)).GetWeight((time), (blendInOut), (blendInOut));
		}

		public float GetTrackWeight(float time, float blendIn, float blendOut)
		{
			return ((Slate.IDirectable)(this)).GetWeight((time), (blendIn), (blendOut));
		}

		public void DeleteAllAction()
		{
			for (int num = ((CutsceneTrack)(this)).clips.Count - 1; num >= 0; num--)
			{
				((CutsceneTrack)(this)).DeleteAction((Slate.ActionClip)(((CutsceneTrack)(this)).clips[num]), ((0)) != 0);
			}
		}

		public T FindClip<T>() where T : ActionClip
		{
			foreach (ActionClip item in ((CutsceneTrack)(this)).clips)
			{
				if (item is T result)
				{
					return result;
				}
			}
			return null;
		}

		public T AddAction<T>(float time) where T : ActionClip
		{
			return (T)((CutsceneTrack)(this)).AddAction((System.Type)(typeof(T)), (time), ((0)) != 0);
		}

		public ActionClip AddAction(System.Type type, float time, bool checkAsset = false)
		{
			if (Application.isPlaying)
			{
				return ((CutsceneTrack)(this)).AddActionRunTime((System.Type)(type), (time));
			}
			return null;
		}

		public void DeleteAction(ActionClip action, bool checkAsset = false)
		{
			if (Application.isPlaying)
			{
				((CutsceneTrack)(this)).DeleteActionRunTime((Slate.ActionClip)(action));
			}
		}

		private ActionClip AddActionRunTime(System.Type type, float time)
		{
			ActionClip actionClip = ((GameObject)(((UnityEngine.Component)(this)).gameObject)).AddComponent((System.Type)(type)) as ActionClip;
			((CutsceneTrack)(this)).AddActionInternal((System.Type)(type), (Slate.ActionClip)(actionClip), (time));
			return actionClip;
		}

		private ActionClip AddActionInternal(System.Type type, ActionClip newAction, float time)
		{
			((Slate.ActionClip)(newAction)).startTime = (time);
			((CutsceneTrack)(this)).clips.Add(newAction);
			((Slate.ActionClip)(newAction)).PostCreate((Slate.IDirectable)(this));
			ActionClip actionClip = ((IEnumerable<Slate.ActionClip>)(((CutsceneTrack)(this)).clips)).FirstOrDefault((Func<Slate.ActionClip, bool>)((Func<ActionClip, bool>)((ActionClip a) => ((Slate.ActionClip)(a)).startTime > ((Slate.ActionClip)(newAction)).startTime)));
			if ((UnityEngine.Object)(actionClip) != (UnityEngine.Object)(null))
			{
				((Slate.ActionClip)(newAction)).endTime = (Mathf.Min((((Slate.ActionClip)(newAction)).endTime), (((Slate.ActionClip)(actionClip)).startTime)));
			}
			((Slate.IDirector)(((CutsceneTrack)(this)).root)).Validate();
			return newAction;
		}

		private void DeleteActionRunTime(ActionClip action)
		{
			((CutsceneTrack)(this)).clips.Remove(action);
			UnityEngine.Object.DestroyImmediate((UnityEngine.Object)(action));
			((Slate.IDirector)(((CutsceneTrack)(this)).root)).Validate();
		}
	}
}
