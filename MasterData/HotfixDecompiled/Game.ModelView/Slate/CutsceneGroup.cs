namespace Slate
{
	public abstract class CutsceneGroup : MonoBehaviour, IDirectable
	{
		public enum ActorReferenceMode
		{
			UseOriginal,
			UseInstanceHideOriginal
		}

		public enum ActorInitialTransformation
		{
			UseOriginal,
			UseLocal
		}

		[SerializeField]
		[HideInInspector]
		private List<CutsceneTrack> _tracks = new List<CutsceneTrack>();

		[SerializeField]
		[HideInInspector]
		private List<Section> _sections = new List<Section>();

		[SerializeField]
		[HideInInspector]
		private bool _isCollapsed;

		[SerializeField]
		[HideInInspector]
		private bool _active = true;

		[SerializeField]
		[HideInInspector]
		private bool _isLocked;

		private TransformSnapshot transformSnapshot;

		private ObjectSnapshot objectSnapshot;

		protected GameObject refDuplicateActor;

		public new abstract string name { get; set; }

		public abstract GameObject actor { get; set; }

		public abstract ActorReferenceMode referenceMode { get; set; }

		public abstract ActorInitialTransformation initialTransformation { get; set; }

		public abstract Vector3 initialLocalPosition { get; set; }

		public abstract Vector3 initialLocalRotation { get; set; }

		public abstract bool displayVirtualMeshGizmo { get; set; }

		public abstract string Tag { get; set; }

		public List<CutsceneTrack> tracks
		{
			get
			{
				return _tracks;
			}
			set
			{
				_tracks = value;
			}
		}

		public List<Section> sections
		{
			get
			{
				return _sections;
			}
			set
			{
				_sections = value;
			}
		}

		IEnumerable<IDirectable> IDirectable.children => ((IEnumerable)(((CutsceneGroup)(this)).tracks)).Cast<Slate.IDirectable>();

		float IDirectable.startTime => 0f;

		float IDirectable.endTime
		{
			get
			{
				IDirector director = ((CutsceneGroup)(this)).root;
				if (director == null)
				{
					return 0f;
				}
				return ((Slate.IDirector)(director)).length;
			}
		}

		float IDirectable.blendIn => 0f;

		float IDirectable.blendOut => 0f;

		bool IDirectable.canCrossBlend => false;

		bool IDirectable.loop => false;

		IDirectable IDirectable.parent => null;

		public IDirector root { get; private set; }

		public IDirector parentCutscene { get; private set; }

		public bool isActive
		{
			get
			{
				return _active;
			}
			set
			{
				if (_active != value)
				{
					_active = value;
					if (((CutsceneGroup)(this)).root != null)
					{
						((Slate.IDirector)(((CutsceneGroup)(this)).root)).Validate();
					}
				}
			}
		}

		public bool isCollapsed
		{
			get
			{
				return _isCollapsed;
			}
			set
			{
				_isCollapsed = value;
			}
		}

		public bool isLocked
		{
			get
			{
				return _isLocked;
			}
			set
			{
				_isLocked = value;
			}
		}

		protected virtual bool RequiresActor => true;

		public event Action<Section> OnSectionReached;

		public override string ToString()
		{
			return ((CutsceneGroup)(this)).name;
		}

		public void Validate(IDirector root, IDirectable parent, IDirector parentCutscene)
		{
			((CutsceneGroup)(this)).root = (Slate.IDirector)(root);
			((CutsceneGroup)(this)).parentCutscene = (Slate.IDirector)(parentCutscene);
			CutsceneTrack[] array = ((UnityEngine.Component)(this)).GetComponentsInChildren<CutsceneTrack>(((1)) != 0);
			for (int i = 0; i < array.Length; i++)
			{
				if (!((CutsceneGroup)(this)).tracks.Contains(array[i]))
				{
					((CutsceneGroup)(this)).tracks.Add(array[i]);
				}
			}
			if (((IEnumerable<CutsceneTrack>)(((CutsceneGroup)(this)).tracks)).Any((Func<CutsceneTrack, bool>)((Func<CutsceneTrack, bool>)((CutsceneTrack t) => (UnityEngine.Object)(t) == (UnityEngine.Object)(null)))))
			{
				((CutsceneGroup)(this)).tracks = (List<CutsceneTrack>)(((IEnumerable<CutsceneTrack>)(array)).ToList());
			}
			((CutsceneGroup)(this)).sections = (List<Section>)(((IEnumerable<Section>)(((IEnumerable<Section>)(((CutsceneGroup)(this)).sections)).OrderBy((Func<Section, float>)((Func<Section, float>)((Section s) => ((Section)(s)).time))))).ToList());
		}

		public Section GetSectionByName(string name)
		{
			if (name.ToUpper() == "INTRO")
			{
				return new Section("Intro", 0f);
			}
			return ((CutsceneGroup)(this)).sections.Find((Section s) => ((Section)(s)).name.ToUpper() == name.ToUpper());
		}

		public Section GetSectionByUID(string UID)
		{
			return ((CutsceneGroup)(this)).sections.Find((Section s) => ((Section)(s)).UID == UID);
		}

		public Section GetSectionAfter(float time)
		{
			return ((IEnumerable<Section>)(((CutsceneGroup)(this)).sections)).FirstOrDefault((Func<Section, bool>)((Func<Section, bool>)((Section s) => ((Section)(s)).time > time)));
		}

		public Section GetSectionBefore(float time)
		{
			return ((IEnumerable<Section>)(((CutsceneGroup)(this)).sections)).LastOrDefault((Func<Section, bool>)((Func<Section, bool>)((Section s) => ((Section)(s)).time < time)));
		}

		bool IDirectable.Initialize()
		{
			for (int i = 0; i < ((CutsceneGroup)(this)).sections.Count; i++)
			{
				((Section)(((CutsceneGroup)(this)).sections[i])).ResetLoops();
			}
			if (((CutsceneGroup)(this)).root != null && !((Slate.IDirector)(((CutsceneGroup)(this)).root)).isReSampleFrame && ((CutsceneGroup)(this)).referenceMode == ActorReferenceMode.UseInstanceHideOriginal)
			{
				((CutsceneGroup)(this)).TryInstantiateLocalActor();
			}
			if ((UnityEngine.Object)(((CutsceneGroup)(this)).actor) == (UnityEngine.Object)(null))
			{
				return !((CutsceneGroup)(this)).RequiresActor;
			}
			return true;
		}

		void IDirectable.Enter()
		{
			if (!((Slate.IDirector)(((CutsceneGroup)(this)).root)).isReSampleFrame)
			{
				switch (((CutsceneGroup)(this)).referenceMode)
				{
				case ActorReferenceMode.UseOriginal:
					((CutsceneGroup)(this)).StoreActorState();
					break;
				case ActorReferenceMode.UseInstanceHideOriginal:
					((CutsceneGroup)(this)).TryInstantiateLocalActor();
					break;
				}
				ActorInitialTransformation actorInitialTransformation = ((CutsceneGroup)(this)).initialTransformation;
				if (actorInitialTransformation != ActorInitialTransformation.UseOriginal && actorInitialTransformation == ActorInitialTransformation.UseLocal)
				{
					((CutsceneGroup)(this)).SetActorLocalCoords();
				}
			}
		}

		void IDirectable.Reverse()
		{
			if (!((Slate.IDirector)(((CutsceneGroup)(this)).root)).isReSampleFrame)
			{
				switch (((CutsceneGroup)(this)).referenceMode)
				{
				case ActorReferenceMode.UseOriginal:
					((CutsceneGroup)(this)).RestoreActorState();
					break;
				}
				if (((CutsceneGroup)(this)).initialTransformation != ActorInitialTransformation.UseOriginal)
				{
					_ = 1;
				}
			}
		}

		void IDirectable.Update(float time, float previousTime)
		{
			if (((Slate.IDirector)(((CutsceneGroup)(this)).root)).isReSampleFrame || OnSectionReached == null)
			{
				return;
			}
			for (int i = 0; i < ((CutsceneGroup)(this)).sections.Count; i++)
			{
				Section section = ((CutsceneGroup)(this)).sections[i];
				if (time >= ((Section)(section)).time && previousTime < ((Section)(section)).time && ((Slate.IDirectable)(this)).WithinBufferTriggerRange((time), (previousTime), ((0)) != 0))
				{
					OnSectionReached(section);
				}
				if (time > ((Section)(section)).time && previousTime > ((Section)(section)).time && i > 0)
				{
					((Section)(((CutsceneGroup)(this)).sections[i - 1])).ResetLoops();
				}
			}
		}

		void IDirectable.Exit()
		{
			if (!((Slate.IDirector)(((CutsceneGroup)(this)).root)).isReSampleFrame && Application.isPlaying)
			{
				ActorReferenceMode actorReferenceMode = ((CutsceneGroup)(this)).referenceMode;
				if (actorReferenceMode != ActorReferenceMode.UseOriginal && actorReferenceMode == ActorReferenceMode.UseInstanceHideOriginal)
				{
					((CutsceneGroup)(this)).RequestLocalActorRelease();
				}
				if (((CutsceneGroup)(this)).initialTransformation != ActorInitialTransformation.UseOriginal)
				{
					_ = 1;
				}
			}
		}

		void IDirectable.ReverseEnter()
		{
			if (!((Slate.IDirector)(((CutsceneGroup)(this)).root)).isReSampleFrame && Application.isPlaying)
			{
				ActorReferenceMode actorReferenceMode = ((CutsceneGroup)(this)).referenceMode;
				if (actorReferenceMode != ActorReferenceMode.UseOriginal && actorReferenceMode == ActorReferenceMode.UseInstanceHideOriginal)
				{
					((CutsceneGroup)(this)).TryInstantiateLocalActor();
				}
				if (((CutsceneGroup)(this)).initialTransformation != ActorInitialTransformation.UseOriginal)
				{
					_ = 1;
				}
			}
		}

		void IDirectable.RootEnabled()
		{
		}

		void IDirectable.RootDisabled()
		{
			((CutsceneGroup)(this)).OnRootDisabled();
		}

		protected virtual void OnRootDisabled()
		{
		}

		void IDirectable.RootUpdated(float time, float previousTime)
		{
		}

		void IDirectable.RootDestroyed()
		{
			ActorReferenceMode actorReferenceMode = ((CutsceneGroup)(this)).referenceMode;
			if (actorReferenceMode != ActorReferenceMode.UseOriginal && actorReferenceMode == ActorReferenceMode.UseInstanceHideOriginal)
			{
				((CutsceneGroup)(this)).ReleaseLocalActorInstance();
			}
		}

		void IDirectable.RootPreDisabled()
		{
		}

		private void StoreActorState()
		{
			if (!Application.isPlaying && !(UnityEngine.Object)(((CutsceneGroup)(this)).actor) == (UnityEngine.Object)(null) && objectSnapshot == null && transformSnapshot == null)
			{
				objectSnapshot = new ObjectSnapshot(((CutsceneGroup)(this)).actor);
				transformSnapshot = new TransformSnapshot(((CutsceneGroup)(this)).actor, TransformSnapshot.StoreMode.All);
			}
		}

		private void RestoreActorState()
		{
			if (objectSnapshot != null)
			{
				((ObjectSnapshot)(objectSnapshot)).Restore();
				objectSnapshot = null;
			}
			if (transformSnapshot != null)
			{
				((TransformSnapshot)(transformSnapshot)).Restore();
				transformSnapshot = null;
			}
		}

		public virtual void TryInstantiateLocalActor()
		{
			if ((UnityEngine.Object)(refDuplicateActor) == (UnityEngine.Object)(null))
			{
				GameObject gameObject = ((CutsceneGroup)(this)).actor;
				if (((CutsceneGroup)(this)).root != null)
				{
					refDuplicateActor = UnityEngine.Object.Instantiate((GameObject)(gameObject), (Transform)(((GameObject)(((Slate.IDirector)(((CutsceneGroup)(this)).root)).context)).transform));
				}
				else
				{
					refDuplicateActor = UnityEngine.Object.Instantiate((GameObject)(gameObject));
				}
				((GameObject)(gameObject)).SetActive(((0)) != 0);
				((GameObject)(refDuplicateActor)).SetActive(((0)) != 0);
				((UnityEngine.Object)(refDuplicateActor)).hideFlags = (HideFlags)(52);
				((CutsceneGroup)(this)).RefreshActorLightmapData();
			}
		}

		public void RefreshActorLightmapData()
		{
			if (YIUIComponent.ClientScene != null)
			{
				SceneLoaderComponent sceneLoaderComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<SceneLoaderComponent>();
				if (sceneLoaderComponent != null && (UnityEngine.Object)(((SceneLoaderComponent)(sceneLoaderComponent)).PrefabLightmapData) != (UnityEngine.Object)(null))
				{
					((PrefabLightmapData)(((SceneLoaderComponent)(sceneLoaderComponent)).PrefabLightmapData)).UpdateCacheRenderer((GameObject)(((CutsceneGroup)(this)).actor));
				}
			}
		}

		protected virtual void RequestLocalActorRelease()
		{
			((CutsceneGroup)(this)).ReleaseLocalActorInstance();
		}

		public virtual void ReleaseLocalActorInstance()
		{
			if ((UnityEngine.Object)(refDuplicateActor) != (UnityEngine.Object)(null))
			{
				UnityEngine.Object.DestroyImmediate((UnityEngine.Object)(refDuplicateActor));
				refDuplicateActor = null;
			}
			if ((UnityEngine.Object)(((CutsceneGroup)(this)).actor) != (UnityEngine.Object)(null))
			{
				((GameObject)(((CutsceneGroup)(this)).actor)).SetActive(((1)) != 0);
			}
		}

		private void SetActorLocalCoords()
		{
			((Transform)(((GameObject)(((CutsceneGroup)(this)).actor)).transform)).position = (((Slate.IDirectable)(this)).TransformPosition((((CutsceneGroup)(this)).initialLocalPosition), (Slate.TransformSpace)(0)));
			((Transform)(((GameObject)(((CutsceneGroup)(this)).actor)).transform)).rotation = (((Slate.IDirectable)(this)).TransformRotation((((CutsceneGroup)(this)).initialLocalRotation), (Slate.TransformSpace)(0)));
		}

		protected GameObject ResolveActor(GameObject original)
		{
			if (!(UnityEngine.Object)(refDuplicateActor) != (UnityEngine.Object)(null))
			{
				return original;
			}
			return refDuplicateActor;
		}

		public bool CanAddTrack(CutsceneTrack track)
		{
			if (!(UnityEngine.Object)(track) != (UnityEngine.Object)(null))
			{
				return false;
			}
			return ((CutsceneGroup)(this)).CanAddTrackOfType((System.Type)(track.GetType()));
		}

		public bool CanAddTrackOfType(System.Type type)
		{
			if (type == null || !type.IsSubclassOf(typeof(CutsceneTrack)) || type.IsAbstract)
			{
				return false;
			}
			if (type.IsDefined(typeof(UniqueElementAttribute), inherit: true) && (UnityEngine.Object)(((IEnumerable<CutsceneTrack>)(((CutsceneGroup)(this)).tracks)).FirstOrDefault((Func<CutsceneTrack, bool>)((Func<CutsceneTrack, bool>)((CutsceneTrack t) => t.GetType() == type)))) != (UnityEngine.Object)(null))
			{
				return false;
			}
			if (!((CutsceneGroup)(this)).IsAttachableToThisGroup((System.Type)(type)))
			{
				return false;
			}
			return true;
		}

		private bool IsAttachableToThisGroup(System.Type trackType)
		{
			if (trackType == null)
			{
				return false;
			}
			AttachableAttribute attachableAttribute = Slate.ReflectionTools.RTGetAttribute<Slate.AttachableAttribute>((System.Type)(trackType), ((1)) != 0);
			if (attachableAttribute == null || attachableAttribute.types == null)
			{
				return false;
			}
			System.Type selfType = GetType();
			return ((IEnumerable<System.Type>)(attachableAttribute.types)).Any((Func<System.Type, bool>)((Func<System.Type, bool>)((System.Type t) => t != null && t.IsAssignableFrom(selfType))));
		}

		public T AddTrack<T>(string name = null) where T : CutsceneTrack
		{
			return (T)((CutsceneGroup)(this)).AddTrack((System.Type)(typeof(T)), (string)(name));
		}

		public CutsceneTrack AddTrack(System.Type type, string name = null)
		{
			if (!((CutsceneGroup)(this)).CanAddTrackOfType((System.Type)(type)))
			{
				return null;
			}
			CutsceneTrack cutsceneTrack = ((GameObject)(new GameObject(type.Name))).AddComponent((System.Type)(type)) as CutsceneTrack;
			((Transform)(((UnityEngine.Component)(cutsceneTrack)).transform)).SetParent((Transform)(((UnityEngine.Component)(this)).transform));
			((Transform)(((UnityEngine.Component)(cutsceneTrack)).transform)).localPosition = (Vector3.zero);
			if (name != null)
			{
				((CutsceneTrack)(cutsceneTrack)).name = (string)(name);
			}
			int index = ((((IEnumerable<CutsceneTrack>)(((CutsceneGroup)(this)).tracks)).FirstOrDefault() is CameraTrack) ? 1 : 0);
			((CutsceneGroup)(this)).tracks.Insert(index, cutsceneTrack);
			((CutsceneTrack)(cutsceneTrack)).PostCreate((Slate.IDirectable)(this));
			((Slate.IDirector)(((CutsceneGroup)(this)).root)).Validate();
			return cutsceneTrack;
		}

		public void DeleteTrack(CutsceneTrack track)
		{
			((CutsceneGroup)(this)).tracks.Remove(track);
			UnityEngine.Object.DestroyImmediate((UnityEngine.Object)(((UnityEngine.Component)(track)).gameObject));
			((Slate.IDirector)(((CutsceneGroup)(this)).root)).Validate();
		}

		public T GetOrAddTrack<T>() where T : CutsceneTrack
		{
			T val = ((CutsceneGroup)(this)).FindTrack((System.Type)(typeof(T))) as T;
			if ((UnityEngine.Object)(val) == (UnityEngine.Object)(null))
			{
				return AddTrack<T>();
			}
			return val;
		}

		public CutsceneTrack FindTrack(System.Type trackType)
		{
			for (int i = 0; i < ((CutsceneGroup)(this)).tracks.Count; i++)
			{
				if (((CutsceneGroup)(this)).tracks[i].GetType() == trackType)
				{
					return ((CutsceneGroup)(this)).tracks[i];
				}
			}
			return null;
		}

		public T FindTrack<T>() where T : CutsceneTrack
		{
			foreach (CutsceneTrack item in ((CutsceneGroup)(this)).tracks)
			{
				if (item is T result)
				{
					return result;
				}
			}
			return null;
		}
	}
}
