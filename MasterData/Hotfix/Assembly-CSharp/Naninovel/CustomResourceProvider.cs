using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Naninovel;

public class CustomResourceProvider : ResourceProvider
{
	private readonly IReadOnlyDictionary<string, Type> customResources;

	private readonly Dictionary<Type, ProjectResourceProvider.TypeRedirector> redirectors;

	public string RootPath { get; }

	public CustomResourceProvider()
	{
		IResourceProviderManager service = Engine.GetService<IResourceProviderManager>();
		RootPath = service.Configuration.ProjectRootPath;
		customResources = new Dictionary<string, Type>();
		redirectors = new Dictionary<Type, ProjectResourceProvider.TypeRedirector>();
		customResources = GetCustomResources();
		redirectors = new Dictionary<Type, ProjectResourceProvider.TypeRedirector>();
		foreach (KeyValuePair<string, Type> customResource in customResources)
		{
			LocationsCache.Add(new CachedResourceLocation(customResource.Key, customResource.Value));
		}
		IReadOnlyDictionary<string, Type> GetCustomResources()
		{
			string prefixFilter = (string.IsNullOrEmpty(RootPath) ? null : (RootPath + "/"));
			return CustomResources.Get().GetAllResources(prefixFilter);
		}
	}

	public override bool SupportsType<T>()
	{
		return true;
	}

	public virtual void AddRedirector<TSource, TRedirect>(IConverter<TRedirect, TSource> redirectToSourceConverter)
	{
		Type typeFromHandle = typeof(TSource);
		if (!redirectors.ContainsKey(typeFromHandle))
		{
			ProjectResourceProvider.TypeRedirector typeRedirector = new ProjectResourceProvider.TypeRedirector(typeFromHandle, typeof(TRedirect), redirectToSourceConverter);
			redirectors.Add(typeRedirector.SourceType, typeRedirector);
		}
	}

	protected override LoadResourceRunner<T> CreateLoadResourceRunner<T>(string path)
	{
		return new CustomResourceLoader<T>(this, RootPath, path, redirectors.ContainsKey(typeof(T)) ? redirectors.get_Item(typeof(T)) : null, LogMessage);
	}

	protected override LocateFoldersRunner CreateLocateFoldersRunner(string path)
	{
		return new ProjectFolderLocator(this, path, customResources);
	}

	protected override LocateResourcesRunner<T> CreateLocateResourcesRunner<T>(string path)
	{
		return new ProjectResourceLocator<T>(this, path, customResources);
	}

	protected override void DisposeResource(Resource resource)
	{
		if (resource.Valid)
		{
			if (redirectors.Count > 0 && redirectors.ContainsKey(resource.Object.GetType()))
			{
				ObjectUtils.DestroyOrImmediate(resource.Object);
			}
			else if (!(resource.Object is GameObject) && !(resource.Object is Component))
			{
				Resources.UnloadAsset(resource.Object);
			}
		}
	}

	protected override bool AreTypesCompatible(Type sourceType, Type targetType)
	{
		if (!base.AreTypesCompatible(sourceType, targetType))
		{
			return redirectors.Values.Any((ProjectResourceProvider.TypeRedirector r) => r.SourceType == sourceType && r.RedirectType == targetType);
		}
		return true;
	}
}
