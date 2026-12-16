using System.Runtime.InteropServices;
using Foundation;
using MediaPipeTasksVision;
using ObjCRuntime;

namespace MediaPipeTasksVision {
	[Native]
	public enum MPPDelegate : ulong {
		Default,
		Cpu,
		Gpu
	}

	[Native]
	public enum MPPTasksErrorCode : ulong {
		CancelledError = 1,
		UnknownError = 2,
		InvalidArgumentError = 3,
		DeadlineExceededError = 4,
		NotFoundError = 5,
		AlreadyExistsError = 6,
		PermissionDeniedError = 7,
		ResourceExhaustedError = 8,
		FailedPreconditionError = 9,
		AbortedError = 10,
		OutOfRangeError = 11,
		UnimplementedError = 12,
		InternalError = 13,
		UnavailableError = 14,
		DataLossError = 15,
		UnauthenticatedError = 16,
		AudioRecordPermissionDeniedError = 17,
		AudioRecordPermissionUndeterminedError = 18,
		AudioRecordWaitingForNewMicInputError = 19,
		AudioRecordNotTappingMicError = 20,
		First = CancelledError,
		Last = AudioRecordNotTappingMicError
	}

	[Native]
	public enum MPPCoreRunningMode : ulong {
		Unspecified,
		Image,
		Video,
		LiveStream,
		AudioClips,
		AudioStream
	}

	[Native]
	public enum MPPRunningMode : ulong {
		Image,
		Video,
		LiveStream
	}

	public static class CFunctions {
		public static string MPPRunningModeDisplayName (MPPRunningMode runningMode) =>
			runningMode switch {
				MPPRunningMode.Image => "Image",
				MPPRunningMode.Video => "Video",
				MPPRunningMode.LiveStream => "Live Stream",
				_ => ""
			};

		public static MPPCoreRunningMode MMPCoreRunningModeFromVisionRunningMode (MPPRunningMode runningMode) =>
			runningMode switch {
				MPPRunningMode.Image => MPPCoreRunningMode.Image,
				MPPRunningMode.Video => MPPCoreRunningMode.Video,
				MPPRunningMode.LiveStream => MPPCoreRunningMode.LiveStream,
				_ => MPPCoreRunningMode.Unspecified
			};
	}

	[Native]
	public enum MPPHandLandmark : ulong {
		Wrist,
		ThumbCMC,
		ThumbMCP,
		ThumbIP,
		ThumbTIP,
		IndexFingerMCP,
		IndexFingerPIP,
		IndexFingerDIP,
		IndexFingerTIP,
		MiddleFingerMCP,
		MiddleFingerPIP,
		MiddleFingerDIP,
		MiddleFingerTIP,
		RingFingerMCP,
		RingFingerPIP,
		RingFingerDIP,
		RingFingerTIP,
		PinkyMCP,
		PinkyPIP,
		PinkyDIP,
		PinkyTIP
	}

	[Native]
	public enum MPPMaskDataType : ulong {
		UInt8,
		Float32
	}

	[Native]
	public enum MPPBrushMode : ulong {
		Unspecified = 0,
		Positive = 1,
		Negative = 2,
		Lasso = 3
	}

	[Native]
	public enum MPPImageSourceType : long {
		Image = 0,
		PixelBuffer = 1,
		SampleBuffer = 2
	}
}
