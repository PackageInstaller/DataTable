namespace UnityEngine.Rendering.Universal
{
	internal class ShadowCasterGroup2DManager
	{
		private static List<ShadowCasterGroup2D> s_ShadowCasterGroups;

		public static List<ShadowCasterGroup2D> shadowCasterGroups
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(606))
				{
					return WrappersManagerImpl.GetPatch(606).__Gen_Wrap_244();
				}
				return s_ShadowCasterGroups;
			}
		}

		public static void CacheValues()
		{
			if (WrappersManagerImpl.IsPatched(644))
			{
				WrappersManagerImpl.GetPatch(644).__Gen_Wrap_262();
			}
			else
			{
				if (shadowCasterGroups == null)
				{
					return;
				}
				for (int i = 0; i < shadowCasterGroups.Count; i++)
				{
					if (shadowCasterGroups[i] != null)
					{
						shadowCasterGroups[i].CacheValues();
					}
				}
			}
		}

		public static void AddShadowCasterGroupToList(ShadowCasterGroup2D shadowCaster, List<ShadowCasterGroup2D> list)
		{
			if (WrappersManagerImpl.IsPatched(855))
			{
				WrappersManagerImpl.GetPatch(855).__Gen_Wrap_38(shadowCaster, list);
				return;
			}
			int num = 0;
			for (num = 0; num < list.Count && shadowCaster.GetShadowGroup() != list[num].GetShadowGroup(); num++)
			{
			}
			list.Insert(num, shadowCaster);
		}

		public static void RemoveShadowCasterGroupFromList(ShadowCasterGroup2D shadowCaster, List<ShadowCasterGroup2D> list)
		{
			if (WrappersManagerImpl.IsPatched(859))
			{
				WrappersManagerImpl.GetPatch(859).__Gen_Wrap_38(shadowCaster, list);
			}
			else
			{
				list.Remove(shadowCaster);
			}
		}

		private static CompositeShadowCaster2D FindTopMostCompositeShadowCaster(ShadowCaster2D shadowCaster)
		{
			if (WrappersManagerImpl.IsPatched(985))
			{
				return WrappersManagerImpl.GetPatch(985).__Gen_Wrap_377(shadowCaster);
			}
			CompositeShadowCaster2D result = null;
			Transform parent = shadowCaster.transform.parent;
			while (parent != null)
			{
				if (parent.TryGetComponent<CompositeShadowCaster2D>(out var component))
				{
					result = component;
				}
				parent = parent.parent;
			}
			return result;
		}

		public static bool AddToShadowCasterGroup(ShadowCaster2D shadowCaster, ref ShadowCasterGroup2D shadowCasterGroup)
		{
			if (WrappersManagerImpl.IsPatched(984))
			{
				return WrappersManagerImpl.GetPatch(984).__Gen_Wrap_378(shadowCaster, ref shadowCasterGroup);
			}
			ShadowCasterGroup2D component = FindTopMostCompositeShadowCaster(shadowCaster);
			if (component == null)
			{
				shadowCaster.TryGetComponent<ShadowCasterGroup2D>(out component);
			}
			if (component != null && shadowCasterGroup != component)
			{
				component.RegisterShadowCaster2D(shadowCaster);
				shadowCasterGroup = component;
				return true;
			}
			return false;
		}

		public static void RemoveFromShadowCasterGroup(ShadowCaster2D shadowCaster, ShadowCasterGroup2D shadowCasterGroup)
		{
			if (WrappersManagerImpl.IsPatched(981))
			{
				WrappersManagerImpl.GetPatch(981).__Gen_Wrap_38(shadowCaster, shadowCasterGroup);
				return;
			}
			if (shadowCasterGroup != null)
			{
				shadowCasterGroup.UnregisterShadowCaster2D(shadowCaster);
			}
			if (shadowCasterGroup == shadowCaster)
			{
				RemoveGroup(shadowCasterGroup);
			}
		}

		public static void AddGroup(ShadowCasterGroup2D group)
		{
			if (WrappersManagerImpl.IsPatched(854))
			{
				WrappersManagerImpl.GetPatch(854).__Gen_Wrap_1(group);
			}
			else if (!(group == null))
			{
				if (s_ShadowCasterGroups == null)
				{
					s_ShadowCasterGroups = new List<ShadowCasterGroup2D>();
				}
				AddShadowCasterGroupToList(group, s_ShadowCasterGroups);
			}
		}

		public static void RemoveGroup(ShadowCasterGroup2D group)
		{
			if (WrappersManagerImpl.IsPatched(858))
			{
				WrappersManagerImpl.GetPatch(858).__Gen_Wrap_1(group);
			}
			else if (group != null && s_ShadowCasterGroups != null)
			{
				RemoveShadowCasterGroupFromList(group, s_ShadowCasterGroups);
			}
		}
	}
}
