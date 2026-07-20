package net.dot.android;

public class ApplicationRegistration {

	public static android.content.Context Context;

	public static void registerApplications ()
	{
		// Application and Instrumentation ACWs must be registered first.
		mono.android.Runtime.register ("Rayo.Android.Application, Rayo.Android, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null", crc643fb0a02b376ce0cc.Application.class, crc643fb0a02b376ce0cc.Application.__md_methods);
		mono.android.Runtime.register ("Avalonia.Android.AvaloniaAndroidApplication`1, Avalonia.Android, Version=12.0.4.0, Culture=neutral, PublicKeyToken=c8d484a7012f9a8b", crc6431345fe65afe8d98.AvaloniaAndroidApplication_1.class, crc6431345fe65afe8d98.AvaloniaAndroidApplication_1.__md_methods);
		
	}
}
