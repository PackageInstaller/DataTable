using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar;

public abstract class AvatarBase : MonoBehaviour
{
	public ContextBase context;

	public AvatarData avatarData;

	public RendererAsset defaultRendererAsset;

	public RecipeBase recipe;

	public RecipeBase[] additionalRecipes;

	public GeneratorBase generator;

	public RuntimeAnimatorController animationController;

	protected RaceData umaRace;

	public DataEvent CharacterCreated;

	public DataEvent CharacterBegun;

	public DataEvent CharacterDestroyed;

	public DataEvent CharacterUpdated;

	public DataEvent CharacterDnaUpdated;

	public DataEvent AnimatorStateSaved;

	public DataEvent AnimatorStateRestored;

	public virtual void Start()
	{
		Initialize();
	}

	public void Initialize()
	{
		if (context == null)
		{
			context = ContextBase.Instance;
		}
		if (avatarData == null && !TryGetComponent<AvatarData>(out avatarData))
		{
			avatarData = gameObject.AddComponent<AvatarData>();
			avatarData.hideFlags = HideFlags.DontSave;
			avatarData.umaRecipe = new AvatarData.Recipe();
			if (generator != null && !generator.gameObject.activeInHierarchy)
			{
				if (Debug.isDebugBuild)
				{
					Debug.LogError("Invalid UMA Generator on Avatar.", gameObject);
					Debug.LogError("UMA generators must be active scene objects!", generator.gameObject);
				}
				generator = null;
			}
		}
		if (generator != null)
		{
			avatarData.generator = generator;
		}
		if (CharacterCreated != null)
		{
			avatarData.CharacterCreated = CharacterCreated;
		}
		if (CharacterBegun != null)
		{
			avatarData.CharacterBegun = CharacterBegun;
		}
		if (CharacterDestroyed != null)
		{
			avatarData.CharacterDestroyed = CharacterDestroyed;
		}
		if (CharacterUpdated != null)
		{
			avatarData.CharacterUpdated = CharacterUpdated;
		}
		if (CharacterDnaUpdated != null)
		{
			avatarData.CharacterDnaUpdated = CharacterDnaUpdated;
		}
		if (AnimatorStateSaved != null)
		{
			avatarData.AnimatorStateSaved = AnimatorStateSaved;
		}
		if (AnimatorStateRestored != null)
		{
			avatarData.AnimatorStateRestored = AnimatorStateRestored;
		}
	}

	public virtual void Load(RecipeBase recipe)
	{
		Load(recipe, (RecipeBase[])null);
	}

	public virtual void Load(RecipeBase recipe, params RecipeBase[] umaAdditionalRecipes)
	{
		if (!(recipe == null))
		{
			if (avatarData == null)
			{
				Initialize();
			}
			this.recipe = recipe;
			recipe.Load(avatarData.umaRecipe, context);
			avatarData.AddAdditionalRecipes(umaAdditionalRecipes, context);
			if (umaRace != avatarData.umaRecipe.raceData)
			{
				UpdateNewRace();
			}
			else
			{
				UpdateSameRace();
			}
		}
	}

	public void UpdateSameRace()
	{
		if (animationController != null)
		{
			avatarData.animationController = animationController;
		}
		avatarData.Dirty(dnaDirty: true, textureDirty: true, meshDirty: true, additionalSkeletonDirty: true);
	}

	public void UpdateNewRace()
	{
		umaRace = avatarData.umaRecipe.raceData;
		if (animationController != null)
		{
			avatarData.animationController = animationController;
		}
		avatarData.generator = generator;
		avatarData.Dirty(dnaDirty: true, textureDirty: true, meshDirty: true, additionalSkeletonDirty: true);
	}

	public virtual void Hide()
	{
		Hide(true);
	}

	public virtual void Hide(bool DestroyRoot = true)
	{
		if (avatarData != null)
		{
			avatarData.CleanTextures();
			avatarData.CleanMesh(destroyRenderer: true);
			avatarData.CleanAvatar();
			if (DestroyRoot)
			{
				AvatarUtils.DestroySceneObject(avatarData.umaRoot);
				avatarData.umaRoot = null;
				avatarData.skeleton = null;
			}
			avatarData.SetRenderers(null);
			avatarData.animator = null;
			avatarData.firstBake = true;
		}
		umaRace = null;
	}

	public virtual void Show()
	{
		if (recipe != null)
		{
			Load(recipe);
		}
		else if (umaRace != avatarData.umaRecipe.raceData)
		{
			UpdateNewRace();
		}
		else
		{
			UpdateSameRace();
		}
	}

	private void OnDrawGizmosSelected()
	{
		Gizmos.color = Color.white;
		Gizmos.DrawWireCube(transform.position, new Vector3(0.6f, 0.2f, 0.6f));
	}
}
