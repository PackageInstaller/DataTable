using System;
using UnityEngine;

namespace Lens.Gameplay.QTE;

public sealed class QTERunContext
{
	public QTERuntimeConfig config;

	public float duration;

	public RectTransform qteRoot;

	public IQTEPresentationView presentation;

	public IQTEInputService inputService;

	public IQTEAudioService audioService;

	public IQTEResultSink resultSink;

	public Action OnPresentationFinished;

	public Action OnImmediateSuccess;
}
