package com.bzzt.volumeplugin

import android.view.KeyEvent
import android.view.View
import com.unity3d.player.UnityPlayer
import com.unity3d.player.UnityPlayerActivity

class BzztPlayerActivity : UnityPlayerActivity() {

    override fun onWindowFocusChanged(hasFocus: Boolean) {
        super.onWindowFocusChanged(hasFocus)
        if (hasFocus) {
            @Suppress("DEPRECATION")
            window.decorView.systemUiVisibility = View.SYSTEM_UI_FLAG_LAYOUT_STABLE or
                View.SYSTEM_UI_FLAG_LAYOUT_HIDE_NAVIGATION or
                View.SYSTEM_UI_FLAG_LAYOUT_FULLSCREEN or
                View.SYSTEM_UI_FLAG_HIDE_NAVIGATION or
                View.SYSTEM_UI_FLAG_FULLSCREEN or
                View.SYSTEM_UI_FLAG_IMMERSIVE_STICKY
        }
    }

    override fun dispatchKeyEvent(event: KeyEvent): Boolean {
        val payload = when (event.keyCode) {
            KeyEvent.KEYCODE_VOLUME_UP -> if (event.action == KeyEvent.ACTION_DOWN) "UP_DOWN" else "UP_UP"
            KeyEvent.KEYCODE_VOLUME_DOWN -> if (event.action == KeyEvent.ACTION_DOWN) "DOWN_DOWN" else "DOWN_UP"
            else -> null
        }

        if (payload != null) {
            UnityPlayer.UnitySendMessage("VolumeInputManager", "OnNativeVolumeEvent", payload)
            return true
        }

        return super.dispatchKeyEvent(event)
    }
}
