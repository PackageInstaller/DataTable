using System;
using System.IO;
using Framework.Helper;
using Framework.Resource;
using UnityEngine;

namespace Naninovel;

public class CustomResourceLoader<TResource> : LoadResourceRunner<TResource> where TResource : UnityEngine.Object
{
	private readonly Action<string> logAction;

	private readonly ProjectResourceProvider.TypeRedirector redirector;

	public virtual string RootPath { get; }

	public CustomResourceLoader(IResourceProvider provider, string rootPath, string resourcePath, ProjectResourceProvider.TypeRedirector redirector, Action<string> logAction)
		: base(provider, resourcePath)
	{
		RootPath = rootPath;
		this.redirector = redirector;
		this.logAction = logAction;
	}

	public override async UniTask RunAsync()
	{
		float startTime = Time.time;
		string path = (string.IsNullOrEmpty(RootPath) ? Path : (RootPath + "/" + Path));
		Type type = ((redirector != null) ? redirector.RedirectType : typeof(TResource));
		UnityEngine.Object obj = Singleton<AssetsManager>.Get().Load(path, type);
		string fileNameWithoutExtension = System.IO.Path.GetFileNameWithoutExtension(Path);
		TResource val = ((redirector != null) ? (await redirector.ToSourceAsync<TResource>(obj, fileNameWithoutExtension)) : (obj as TResource));
		TResource obj2 = val;
		Resource<TResource> result = new Resource<TResource>(Path, obj2);
		SetResult(result);
		logAction?.Invoke($"Resource `{Path}` loaded over {Time.time - startTime:0.###} seconds.");
	}
}
